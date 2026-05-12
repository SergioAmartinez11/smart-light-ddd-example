using LightSensor.Domain.ValueObjects;

namespace LightSensor.Domain.Events;

public record LightTurnedOffEvent(SensorId SensorId, TimeSpan SessionDuration, DateTime OccurredAt) : IDomainEvent;
