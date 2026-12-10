namespace RandomCoffee.App.Services;

public static class AppSharing
{
    public static bool IsAvailable => DeviceInfo.Platform == DevicePlatform.Android;

    public static async Task ShareApkAsync()
    {
#if ANDROID
        var source = Android.App.Application.Context.ApplicationInfo!.SourceDir!;
        var copy = Path.Combine(FileSystem.CacheDirectory, "random-coffee-urfu.apk");
        File.Copy(source, copy, overwrite: true);
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Random Coffee УрФУ",
            File = new ShareFile(copy, "application/vnd.android.package-archive"),
        });
#else
        await Task.CompletedTask;
#endif
    }
}
