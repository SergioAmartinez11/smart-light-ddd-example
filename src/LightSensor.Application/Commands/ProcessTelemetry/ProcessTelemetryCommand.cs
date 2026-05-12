using MediatR;

namespace LightSensor.Application.Commands.ProcessTelemetry;

public record ProcessTelemetryCommand(
    string SensorId,
    string State,
    byte R,
    byte G,
    byte B,
    DateTime Timestamp) : IRequest;
