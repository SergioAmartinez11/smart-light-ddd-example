namespace LightSensor.Infrastructure.Messaging;

public record TelemetryMessage(
    string SensorId,
    string State,
    ColorPayload Color,
    DateTime Timestamp);

public record ColorPayload(byte R, byte G, byte B);
