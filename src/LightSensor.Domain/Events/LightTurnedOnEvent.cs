using LightSensor.Domain.ValueObjects;

namespace LightSensor.Domain.Events;

public record LightTurnedOnEvent(SensorId SensorId, DateTime OccurredAt) : IDomainEvent;
