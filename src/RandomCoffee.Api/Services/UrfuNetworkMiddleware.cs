using System.Net;

namespace RandomCoffee.Api.Services;

/// <summary>
/// Пускает запросы только из сетей, перечисленных в настройке UrfuNetworks (CIDR).
/// Основная защита всё равно в том, что сервер стоит внутри сети УрФУ и не проброшен наружу,
/// а это вторая линия на случай, если его случайно откроют.
/// </summary>
public class UrfuNetworkMiddleware(RequestDelegate next, IConfiguration config, ILogger<UrfuNetworkMiddleware> logger)
{
    // Список берётся из appsettings.json (массив) или из переменной окружения UrfuNetworks
    // строкой через запятую — так удобнее задавать его в docker compose.
    private readonly IPNetwork[] _networks =
        (config["UrfuNetworks"] is { Length: > 0 } csv
            ? csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : config.GetSection("UrfuNetworks").Get<string[]>() ?? [])
        .Select(IPNetwork.Parse)
        .ToArray();

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress;
        if (ip is { IsIPv4MappedToIPv6: true })
            ip = ip.MapToIPv4();

        if (ip is null || !_networks.Any(n => n.Contains(ip)))
        {
            logger.LogWarning("Запрос не из сети УрФУ: {Ip}", ip);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Подключитесь к сети УрФУ");
            return;
        }

        await next(context);
    }
}
