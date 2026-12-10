using System.Net;

namespace RandomCoffee.Api.Services;

public class UrfuNetworkMiddleware(RequestDelegate next, IConfiguration config, ILogger<UrfuNetworkMiddleware> logger)
{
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
