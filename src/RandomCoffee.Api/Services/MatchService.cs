using Microsoft.EntityFrameworkCore;
using RandomCoffee.Api.Data;
using RandomCoffee.Contracts;

namespace RandomCoffee.Api.Services;

/// <summary>
/// Подбор пары из тех, кто прямо сейчас в поиске.
/// Первый нажавший «Найти» встаёт в очередь, второй забирает случайного из очереди,
/// и сразу создаётся встреча в случайном месте. Потом каждый подтверждает её выбором «буду через N минут»,
/// а время встречи — более позднее из двух обещанных.
/// </summary>
public class MatchService(AppDbContext db)
{
    public static readonly int[] AllowedMinutes = [1, 5, 10];

    /// <summary>Заявки старше этого считаются брошенными (приложение закрыли, не отменив поиск).</summary>
    private static readonly TimeSpan SearchTimeout = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Один процесс API, поэтому простого замка хватает, чтобы двое одновременно нажавших
    /// не разобрали друг друга дважды. Если API когда-нибудь запустят в нескольких экземплярах, тогда и думать.
    /// </summary>
    private static readonly SemaphoreSlim Lock = new(1, 1);

    public async Task<SearchStatusDto> StartAsync(Guid profileId)
    {
        await Lock.WaitAsync();
        try
        {
            var now = DateTimeOffset.UtcNow;
            await db.SearchQueue.Where(s => s.MeetingId == null && s.StartedAt < now - SearchTimeout).ExecuteDeleteAsync();

            var candidates = await db.SearchQueue
                .Where(s => s.MeetingId == null && s.ProfileId != profileId)
                .ToListAsync();

            if (candidates.Count == 0)
            {
                var own = await db.SearchQueue.FindAsync(profileId);
                if (own is null)
                    db.SearchQueue.Add(new SearchEntry { ProfileId = profileId, StartedAt = now });
                else
                {
                    own.StartedAt = now;
                    own.MeetingId = null;
                }
                await db.SaveChangesAsync();
                return new SearchStatusDto(true, null);
            }

            var partner = candidates[Random.Shared.Next(candidates.Count)];
            var placeIds = await db.Places.Select(p => p.Id).ToListAsync();

            var meeting = new Meeting
            {
                Id = Guid.NewGuid(),
                FirstProfileId = partner.ProfileId,
                SecondProfileId = profileId,
                PlaceId = placeIds[Random.Shared.Next(placeIds.Count)],
                CreatedAt = now,
            };
            db.Meetings.Add(meeting);

            partner.MeetingId = meeting.Id; // партнёр узнает о встрече при следующем опросе
            await db.SearchQueue.Where(s => s.ProfileId == profileId).ExecuteDeleteAsync();
            await db.SaveChangesAsync();

            return new SearchStatusDto(false, await GetMeetingAsync(meeting.Id, profileId));
        }
        finally
        {
            Lock.Release();
        }
    }

    /// <summary>Опрос статуса. null — студент не в поиске.</summary>
    public async Task<SearchStatusDto?> GetStatusAsync(Guid profileId)
    {
        var entry = await db.SearchQueue.FindAsync(profileId);
        if (entry is null)
            return null;
        if (entry.MeetingId is null)
            return new SearchStatusDto(true, null);

        db.SearchQueue.Remove(entry);
        await db.SaveChangesAsync();
        return new SearchStatusDto(false, await GetMeetingAsync(entry.MeetingId.Value, profileId));
    }

    public Task CancelAsync(Guid profileId) =>
        db.SearchQueue.Where(s => s.ProfileId == profileId && s.MeetingId == null).ExecuteDeleteAsync();

    /// <summary>«Иду» с выбранным «буду через N минут»: подтверждение встречи. Второй раз не меняется.</summary>
    public async Task<MeetingDto?> ConfirmAsync(Guid meetingId, Guid profileId, int arriveInMinutes)
    {
        var meeting = await db.Meetings.FindAsync(meetingId);
        if (meeting is null || (meeting.FirstProfileId != profileId && meeting.SecondProfileId != profileId))
            return null;

        var arriveAt = DateTimeOffset.UtcNow.AddMinutes(arriveInMinutes);
        if (meeting.FirstProfileId == profileId)
            meeting.FirstArriveAt ??= arriveAt;
        else
            meeting.SecondArriveAt ??= arriveAt;
        await db.SaveChangesAsync();
        return await GetMeetingAsync(meetingId, profileId);
    }

    /// <summary>Встреча состоялась: открываем собеседнику свои контакты. Раньше времени встречи нельзя.</summary>
    public async Task<MeetingDto?> ShareContactsAsync(Guid meetingId, Guid profileId)
    {
        var meeting = await db.Meetings.FindAsync(meetingId);
        if (meeting is null || (meeting.FirstProfileId != profileId && meeting.SecondProfileId != profileId))
            return null;

        var meetAt = meeting.FirstArriveAt is { } a && meeting.SecondArriveAt is { } b ? (a > b ? a : b) : (DateTimeOffset?)null;
        if (meetAt is not null && meetAt <= DateTimeOffset.UtcNow)
        {
            if (meeting.FirstProfileId == profileId)
                meeting.FirstSharedContacts = true;
            else
                meeting.SecondSharedContacts = true;
            await db.SaveChangesAsync();
        }
        return await GetMeetingAsync(meetingId, profileId);
    }

    public async Task<MeetingDto?> FindMeetingAsync(Guid meetingId, Guid profileId)
    {
        var meeting = await MeetingsQuery().SingleOrDefaultAsync(m =>
            m.Id == meetingId && (m.FirstProfileId == profileId || m.SecondProfileId == profileId));
        return meeting is null ? null : ToDto(meeting, profileId);
    }

    public async Task<List<MeetingDto>> GetMeetingsAsync(Guid profileId)
    {
        var meetings = await MeetingsQuery()
            .Where(m => m.FirstProfileId == profileId || m.SecondProfileId == profileId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
        return meetings.Select(m => ToDto(m, profileId)).ToList();
    }

    private async Task<MeetingDto> GetMeetingAsync(Guid meetingId, Guid profileId) =>
        ToDto(await MeetingsQuery().SingleAsync(m => m.Id == meetingId), profileId);

    private IQueryable<Meeting> MeetingsQuery() =>
        db.Meetings.AsNoTracking().Include(m => m.FirstProfile).Include(m => m.SecondProfile).Include(m => m.Place);

    private static MeetingDto ToDto(Meeting m, Guid viewerId)
    {
        var iAmFirst = m.FirstProfileId == viewerId;
        var partner = iAmFirst ? m.SecondProfile : m.FirstProfile;
        var mine = iAmFirst ? m.FirstArriveAt : m.SecondArriveAt;
        var theirs = iAmFirst ? m.SecondArriveAt : m.FirstArriveAt;
        var iShared = iAmFirst ? m.FirstSharedContacts : m.SecondSharedContacts;
        var partnerShared = iAmFirst ? m.SecondSharedContacts : m.FirstSharedContacts;
        DateTimeOffset? meetAt = mine is { } a && theirs is { } b ? (a > b ? a : b) : null;
        return new MeetingDto(
            m.Id,
            ProfileMapping.ToDto(partner, withContacts: partnerShared),
            new PlaceDto(m.Place.Id, m.Place.Name, m.Place.Description, m.Place.Hint),
            mine,
            theirs,
            meetAt,
            m.CreatedAt,
            iShared);
    }
}
