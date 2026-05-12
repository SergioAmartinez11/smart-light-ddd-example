using MediatR;

namespace LightSensor.Application.Commands.TurnOnLight;

public record TurnOnLightCommand(string SensorId) : IRequest;
