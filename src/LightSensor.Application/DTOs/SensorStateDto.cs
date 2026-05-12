namespace LightSensor.Application.DTOs;

public record SensorStateDto(
    string SensorId,
    string State,
    string Color,
    TimeSpan TotalOnDuration);
