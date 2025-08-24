using FastEndpoints;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Shared;
using SimpleDistributed.gRPC;
using SimpleDistributed.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<WeatherforecastService>();

builder.Services.AddFastEndpoints();

builder.WebHost.ConfigureKestrel(opts =>
{
    // REST / FastEndpoints
    opts.ListenLocalhost(5121, o =>
        o.Protocols = HttpProtocols.Http1);

    opts.ListenLocalhost(6000, o =>
        o.Protocols = HttpProtocols.Http2);
});

builder.AddHandlerServer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseFastEndpoints();

app.MapHandlers(handlers => 
    handlers.Register<GetWeatherforecaseCommand, GetForecastHandler, List<WeatherForecast>>());

app.Run();