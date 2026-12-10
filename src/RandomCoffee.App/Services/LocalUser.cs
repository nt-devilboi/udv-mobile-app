namespace RandomCoffee.App.Services;

public static class LocalUser
{
    private const string Key = "profile_id";

    public static Guid ProfileId
    {
        get
        {
            if (Guid.TryParse(Preferences.Default.Get(Key, ""), out var id))
                return id;
            id = Guid.NewGuid();
            Preferences.Default.Set(Key, id.ToString());
            return id;
        }
    }

    public static bool HasProfile
    {
        get => Preferences.Default.Get("has_profile", false);
        set => Preferences.Default.Set("has_profile", value);
    }
}
