using LightSensor.Application.DTOs;
using MediatR;

namespace LightSensor.Application.Queries.GetAllSensors;

public record GetAllSensorsQuery : IRequest<IReadOnlyList<SensorStateDto>>;
