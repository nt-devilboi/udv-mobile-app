namespace RandomCoffee.App.Services;

public class AlertService
{
    public Task ShowAsync(string title, string message) =>
        Shell.Current.DisplayAlertAsync(title, message, "OK");
}
