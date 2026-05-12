using LightSensor.Domain.Enums;
using LightSensor.Domain.Events;
using LightSensor.Domain.ValueObjects;

namespace LightSensor.Domain.Aggregates;

public class LightSensorAggregate
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public SensorId Id { get; private set; } = null!;
    public SensorState State { get; private set; }
    public LightColor Color { get; private set; } = LightColor.Off;

    private DateTime? _turnedOnAt;
    private TimeSpan _accumulatedOnDuration;

    private LightSensorAggregate() { }

    private LightSensorAggregate(SensorId id)
    {
        Id = id;
        State = SensorState.Off;
        Color = LightColor.Off;
        _accumulatedOnDuration = TimeSpan.Zero;
    }

    public static LightSensorAggregate Register(SensorId id) => new(id);

    public TimeSpan TotalOnDuration =>
        State == SensorState.On && _turnedOnAt.HasValue
            ? _accumulatedOnDuration + (DateTime.UtcNow - _turnedOnAt.Value)
            : _accumulatedOnDuration;

    public void TurnOn()
    {
        if (State == SensorState.On) return;
        State = SensorState.On;
        _turnedOnAt = DateTime.UtcNow;
        _domainEvents.Add(new LightTurnedOnEvent(Id, DateTime.UtcNow));
    }

    public void TurnOff()
    {
        if (State == SensorState.Off) return;
        var sessionDuration = _turnedOnAt.HasValue
            ? DateTime.UtcNow - _turnedOnAt.Value
            : TimeSpan.Zero;
        _accumulatedOnDuration += sessionDuration;
        _turnedOnAt = null;
        State = SensorState.Off;
        _domainEvents.Add(new LightTurnedOffEvent(Id, sessionDuration, DateTime.UtcNow));
    }

    public void ChangeColor(LightColor color)
    {
        if (Color == color) return;
        Color = color;
        _domainEvents.Add(new ColorChangedEvent(Id, color, DateTime.UtcNow));
    }

    public void ApplyTelemetry(SensorState newState, LightColor newColor, DateTime timestamp)
    {
        if (newState == SensorState.On && State == SensorState.Off)
        {
            State = SensorState.On;
            _turnedOnAt = timestamp;
            _domainEvents.Add(new LightTurnedOnEvent(Id, timestamp));
        }
        else if (newState == SensorState.Off && State == SensorState.On)
        {
            var sessionDuration = _turnedOnAt.HasValue
                ? timestamp - _turnedOnAt.Value
                : TimeSpan.Zero;
            _accumulatedOnDuration += sessionDuration;
            _turnedOnAt = null;
            State = SensorState.Off;
            _domainEvents.Add(new LightTurnedOffEvent(Id, sessionDuration, timestamp));
        }

        if (Color != newColor)
        {
            Color = newColor;
            _domainEvents.Add(new ColorChangedEvent(Id, newColor, timestamp));
        }
    }

    public IReadOnlyList<IDomainEvent> PopDomainEvents()
    {
        var events = _domainEvents.ToList().AsReadOnly();
        _domainEvents.Clear();
        return events;
    }
}
