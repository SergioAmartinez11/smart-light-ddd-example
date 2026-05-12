using MediatR;

namespace LightSensor.Application.Commands.TurnOffLight;

public record TurnOffLightCommand(string SensorId) : IRequest;
