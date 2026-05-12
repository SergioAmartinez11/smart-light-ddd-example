using LightSensor.Domain.Aggregates;
using LightSensor.Domain.Enums;
using LightSensor.Domain.Repositories;
using LightSensor.Domain.ValueObjects;
using MediatR;

namespace LightSensor.Application.Commands.ProcessTelemetry;

public class ProcessTelemetryCommandHandler : IRequestHandler<ProcessTelemetryCommand>
{
    private readonly ILightSensorRepository _repository;

    public ProcessTelemetryCommandHandler(ILightSensorRepository repository) => _repository = repository;

    public async Task Handle(ProcessTelemetryCommand request, CancellationToken cancellationToken)
    {
        var sensorId = SensorId.From(request.SensorId);
        var sensor = await _repository.FindAsync(sensorId, cancellationToken)
            ?? LightSensorAggregate.Register(sensorId);

        var state = Enum.Parse<SensorState>(request.State, ignoreCase: true);
        var color = LightColor.From(request.R, request.G, request.B);

        sensor.ApplyTelemetry(state, color, request.Timestamp);
        await _repository.SaveAsync(sensor, cancellationToken);
    }
}
