namespace RandomCoffee.App.Services;

public static class NameFormat
{
    public static string Initials(string fullName) =>
        string.Concat(Words(fullName).Take(2).Select(w => char.ToUpper(w[0])));

    public static string FirstName(string fullName) =>
        Words(fullName) is { Length: > 1 } words ? words[1] : fullName;

    private static string[] Words(string fullName) => fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
}
