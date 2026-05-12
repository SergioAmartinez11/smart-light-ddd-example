using LightSensor.Domain.Repositories;
using LightSensor.Domain.ValueObjects;
using MediatR;

namespace LightSensor.Application.Commands.TurnOffLight;

public class TurnOffLightCommandHandler : IRequestHandler<TurnOffLightCommand>
{
    private readonly ILightSensorRepository _repository;

    public TurnOffLightCommandHandler(ILightSensorRepository repository) => _repository = repository;

    public async Task Handle(TurnOffLightCommand request, CancellationToken cancellationToken)
    {
        var sensorId = SensorId.From(request.SensorId);
        var sensor = await _repository.FindAsync(sensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor '{request.SensorId}' not found.");

        sensor.TurnOff();
        await _repository.SaveAsync(sensor, cancellationToken);
    }
}
