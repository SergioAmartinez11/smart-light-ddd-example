namespace LightSensor.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
