using LightSensor.Domain.ValueObjects;

namespace LightSensor.Domain.Events;

public record ColorChangedEvent(SensorId SensorId, LightColor NewColor, DateTime OccurredAt) : IDomainEvent;
