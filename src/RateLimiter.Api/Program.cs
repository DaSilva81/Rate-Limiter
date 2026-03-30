using RateLimiter.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITokenBucketStore, InMemoryTokenBucketStore>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var store = context.RequestServices.GetRequiredService<ITokenBucketStore>();
    var key = context.Connection.RemoteIpAddress?.ToString() ?? "anon";

    var bucket = store.GetOrCreate(key);

    if (!bucket.TryConsume())
    {
        context.Response.StatusCode = 429;
        await context.Response.WriteAsync("Too many requests");
        return;
    }

    await next();
});

app.MapGet("/test", () => "OK");

app.Run();
