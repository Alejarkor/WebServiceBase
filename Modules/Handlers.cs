using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace WebServiceBase.Modules;

public static class LogRequestHandler
{
    public static Task Handle(HttpContext ctx)
    {
        Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] {ctx.Request.Method} {ctx.Request.Path}");
        return Task.CompletedTask;
    }
}

public static class PingHandler
{
    public static Task Handle(HttpContext ctx)
        => ctx.Response.WriteAsJsonAsync(new { ok = true, at = DateTime.UtcNow });
}

public static class HelloHandler
{
    public static Task Handle(HttpContext ctx)
    {
        var name = ctx.Request.RouteValues["name"]?.ToString() ?? "anon";
        var shout = string.Equals(ctx.Request.Query["shout"], "true", StringComparison.OrdinalIgnoreCase);

        var message = $"Hello, {name}";
        if (shout) message = message.ToUpperInvariant() + "!!!";

        return ctx.Response.WriteAsJsonAsync(new { message });
    }
}

public static class EchoHandler
{
    public static async Task Handle(HttpContext ctx)
    {
        using var reader = new StreamReader(ctx.Request.Body);
        var raw = await reader.ReadToEndAsync();

        try
        {
            var doc = JsonDocument.Parse(raw); // valida que sea JSON
            await ctx.Response.WriteAsJsonAsync(new { received = doc.RootElement });
        }
        catch
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsJsonAsync(new { error = "Invalid JSON" });
        }
    }
}

public static class UpdateItemHandler
{
    // “BD” en memoria para la demo
    private static readonly Dictionary<string, Item> _db = new();

    public static async Task Handle(HttpContext ctx)
    {
        var id = ctx.Request.RouteValues["id"]?.ToString();
        if (string.IsNullOrWhiteSpace(id))
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsJsonAsync(new { error = "Missing id" });
            return;
        }

        var dto = await ctx.Request.ReadFromJsonAsync<ItemDto>();
        if (dto is null)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsJsonAsync(new { error = "Invalid body" });
            return;
        }

        var item = new Item { Name = dto.Name, Value = dto.Value, UpdatedAtUtc = DateTime.UtcNow };
        _db[id] = item;

        await ctx.Response.WriteAsJsonAsync(new { ok = true, id, item });
    }

    public record ItemDto(string Name, int Value);
    public record Item
    {
        public string Name { get; init; } = "";
        public int Value { get; init; }
        public DateTime UpdatedAtUtc { get; init; }
    }
}

public static class DeleteItemHandler
{
    private static readonly Dictionary<string, UpdateItemHandler.Item> _dbRef
        = typeof(UpdateItemHandler)
            .GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .GetValue(null) as Dictionary<string, UpdateItemHandler.Item>
              ?? new();

    public static async Task Handle(HttpContext ctx)
    {
        var id = ctx.Request.RouteValues["id"]?.ToString();
        if (string.IsNullOrWhiteSpace(id))
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsJsonAsync(new { error = "Missing id" });
            return;
        }

        var removed = _dbRef.Remove(id);
        if (!removed)
        {
            ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            await ctx.Response.WriteAsJsonAsync(new { error = "Not found" });
            return;
        }

        ctx.Response.StatusCode = StatusCodes.Status204NoContent; // típico en DELETE OK
    }
}
