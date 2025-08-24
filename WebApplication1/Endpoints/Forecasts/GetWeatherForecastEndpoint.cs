using FastEndpoints;
using Shared;

namespace WebApplication1.Endpoints.Forecasts;

public class GetWeatherForecastEndpoint : Endpoint<EmptyRequest,  List<WeatherForecast>>
{
    
    public override void Configure()
    {
        Get("/weatherforecasts");
        AllowAnonymous();
    }

    public override async Task HandleAsync(EmptyRequest req, CancellationToken ct)
    {
        var result = await new GetWeatherforecaseCommand().RemoteExecuteAsync();

        Response = result;
    }
}