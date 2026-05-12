using LightSensor.Application.DTOs;
using LightSensor.Domain.Repositories;
using MediatR;

namespace LightSensor.Application.Queries.GetAllSensors;

public class GetAllSensorsQueryHandler : IRequestHandler<GetAllSensorsQuery, IReadOnlyList<SensorStateDto>>
{
    private readonly ILightSensorRepository _repository;

    public GetAllSensorsQueryHandler(ILightSensorRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<SensorStateDto>> Handle(GetAllSensorsQuery request, CancellationToken cancellationToken)
    {
        var sensors = await _repository.GetAllAsync(cancellationToken);
        return sensors
            .Select(s => new SensorStateDto(s.Id.Value, s.State.ToString(), s.Color.ToString(), s.TotalOnDuration))
            .ToList()
            .AsReadOnly();
    }
}
