using LightSensor.Application.DTOs;
using LightSensor.Domain.Repositories;
using LightSensor.Domain.ValueObjects;
using MediatR;

namespace LightSensor.Application.Queries.GetSensorState;

public class GetSensorStateQueryHandler : IRequestHandler<GetSensorStateQuery, SensorStateDto>
{
    private readonly ILightSensorRepository _repository;

    public GetSensorStateQueryHandler(ILightSensorRepository repository) => _repository = repository;

    public async Task<SensorStateDto> Handle(GetSensorStateQuery request, CancellationToken cancellationToken)
    {
        var sensorId = SensorId.From(request.SensorId);
        var sensor = await _repository.FindAsync(sensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor '{request.SensorId}' not found.");

        return new SensorStateDto(
            sensor.Id.Value,
            sensor.State.ToString(),
            sensor.Color.ToString(),
            sensor.TotalOnDuration);
    }
}
