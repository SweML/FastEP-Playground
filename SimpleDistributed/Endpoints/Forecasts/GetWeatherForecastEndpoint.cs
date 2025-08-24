using FastEndpoints;
using Shared;
using SimpleDistributed.Services;

namespace SimpleDistributed.Endpoints.Forecasts;

public class GetWeatherForecastEndpoint : Endpoint<EmptyRequest,  List<WeatherForecast>>
{
    private WeatherforecastService service;

    public GetWeatherForecastEndpoint(WeatherforecastService service)
    {
        this.service = service;
    }
    
    public override void Configure()
    {
        Get("/weatherforecasts");
        AllowAnonymous();
    }

    public override async Task HandleAsync(EmptyRequest req, CancellationToken ct)
    {
        var forecasts = await service.GetForecasts();
        Response = forecasts;
    }
}