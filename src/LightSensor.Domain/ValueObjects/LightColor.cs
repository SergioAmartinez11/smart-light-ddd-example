namespace LightSensor.Domain.ValueObjects;

public record LightColor(byte R, byte G, byte B)
{
    public static LightColor Off => new(0, 0, 0);
    public static LightColor White => new(255, 255, 255);

    public static LightColor From(byte r, byte g, byte b) => new(r, g, b);

    public override string ToString() => $"rgb({R},{G},{B})";
}
