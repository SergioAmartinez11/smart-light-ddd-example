namespace LightSensor.Domain.ValueObjects;

public record SensorId
{
    public string Value { get; }

    private SensorId(string value) => Value = value;

    public static SensorId From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SensorId cannot be empty.", nameof(value));
        return new SensorId(value);
    }

    public override string ToString() => Value;
}
