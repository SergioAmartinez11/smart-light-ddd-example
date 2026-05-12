using LightSensor.Application.DTOs;
using MediatR;

namespace LightSensor.Application.Queries.GetSensorState;

public record GetSensorStateQuery(string SensorId) : IRequest<SensorStateDto>;
