namespace RandomCoffee.App.Services;

public static class ApiSettings
{
    public const string ServerUrl = "http://localhost:5080/";

    public static string BaseUrl =>
        DeviceInfo.Platform == DevicePlatform.Android && DeviceInfo.DeviceType == DeviceType.Virtual
            ? ServerUrl.Replace("localhost", "10.0.2.2")
            : ServerUrl;
}
