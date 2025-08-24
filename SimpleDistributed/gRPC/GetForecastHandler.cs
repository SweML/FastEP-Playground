using FastEndpoints;
using Shared;
using SimpleDistributed.Services;

namespace SimpleDistributed.gRPC;

public sealed class GetForecastHandler(WeatherforecastService service) : ICommandHandler<GetWeatherforecaseCommand, List<WeatherForecast>>
{
    public async Task<List<WeatherForecast>> ExecuteAsync(GetWeatherforecaseCommand command, CancellationToken ct)
    {
        return await service.GetForecasts();
    }
}