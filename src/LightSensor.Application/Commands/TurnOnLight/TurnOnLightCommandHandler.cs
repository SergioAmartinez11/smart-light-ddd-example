using LightSensor.Domain.Repositories;
using LightSensor.Domain.ValueObjects;
using MediatR;

namespace LightSensor.Application.Commands.TurnOnLight;

public class TurnOnLightCommandHandler : IRequestHandler<TurnOnLightCommand>
{
    private readonly ILightSensorRepository _repository;

    public TurnOnLightCommandHandler(ILightSensorRepository repository) => _repository = repository;

    public async Task Handle(TurnOnLightCommand request, CancellationToken cancellationToken)
    {
        var sensorId = SensorId.From(request.SensorId);
        var sensor = await _repository.FindAsync(sensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor '{request.SensorId}' not found.");

        sensor.TurnOn();
        await _repository.SaveAsync(sensor, cancellationToken);
    }
}
