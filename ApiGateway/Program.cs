using ApiGateway.Handlers;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration)
    .AddDelegatingHandler<GatewayHeaderDelegatingHandler>(true);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("Gateway is running"));

await app.UseOcelot();

app.Run();
