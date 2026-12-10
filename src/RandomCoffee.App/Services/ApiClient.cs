using System.Net;
using System.Net.Http.Json;
using RandomCoffee.Contracts;

namespace RandomCoffee.App.Services;

public class ApiClient
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri(ApiSettings.BaseUrl),
        Timeout = TimeSpan.FromSeconds(5),
    };

    public async Task<ProfileDto?> GetProfileAsync(Guid id)
    {
        var response = await SendAsync(() => _http.GetAsync($"api/profiles/{id}"));
        return response.StatusCode == HttpStatusCode.NotFound ? null : await ReadAsync<ProfileDto>(response);
    }

    public async Task SaveProfileAsync(ProfileDto profile) =>
        await ReadAsync<ProfileDto>(await SendAsync(() => _http.PutAsJsonAsync($"api/profiles/{profile.Id}", profile)));

    public async Task<SearchStatusDto> StartSearchAsync(Guid profileId) =>
        await ReadAsync<SearchStatusDto>(await SendAsync(() =>
            _http.PostAsJsonAsync("api/search", new SearchRequestDto(profileId))));

    public async Task<MeetingDto> GetMeetingAsync(Guid meetingId, Guid profileId) =>
        await ReadAsync<MeetingDto>(await SendAsync(() => _http.GetAsync($"api/meetings/{meetingId}/for/{profileId}")));

    public async Task<MeetingDto> ConfirmMeetingAsync(Guid meetingId, Guid profileId, int arriveInMinutes) =>
        await ReadAsync<MeetingDto>(await SendAsync(() =>
            _http.PostAsJsonAsync($"api/meetings/{meetingId}/confirm", new ConfirmRequestDto(profileId, arriveInMinutes))));

    public async Task<SearchStatusDto?> GetSearchStatusAsync(Guid profileId)
    {
        var response = await SendAsync(() => _http.GetAsync($"api/search/{profileId}"));
        return response.StatusCode == HttpStatusCode.NotFound ? null : await ReadAsync<SearchStatusDto>(response);
    }

    public async Task CancelSearchAsync(Guid profileId) =>
        await SendAsync(() => _http.DeleteAsync($"api/search/{profileId}"));

    public async Task<MeetingDto> ShareContactsAsync(Guid meetingId, Guid profileId) =>
        await ReadAsync<MeetingDto>(await SendAsync(() =>
            _http.PostAsJsonAsync($"api/meetings/{meetingId}/share-contacts", new ProfileActionDto(profileId))));

    public async Task<List<MeetingDto>> GetMeetingsAsync(Guid profileId) =>
        await ReadAsync<List<MeetingDto>>(await SendAsync(() => _http.GetAsync($"api/meetings/{profileId}")));

    private static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            var response = await send();
            if (response.StatusCode == HttpStatusCode.Forbidden)
                throw new NoUrfuNetworkException();
            return response;
        }
        catch (HttpRequestException e) { throw new NoUrfuNetworkException(e); }
        catch (TaskCanceledException e) { throw new NoUrfuNetworkException(e); }
        catch (WebException e) { throw new NoUrfuNetworkException(e); }
        catch (IOException e) { throw new NoUrfuNetworkException(e); }
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            return (await response.Content.ReadFromJsonAsync<T>())!;
        }
        catch (HttpRequestException e) { throw new NoUrfuNetworkException(e); }
        catch (WebException e) { throw new NoUrfuNetworkException(e); }
        catch (IOException e) { throw new NoUrfuNetworkException(e); }
    }
}
