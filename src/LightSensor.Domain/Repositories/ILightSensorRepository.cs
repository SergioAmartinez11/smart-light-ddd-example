using LightSensor.Domain.Aggregates;
using LightSensor.Domain.ValueObjects;

namespace LightSensor.Domain.Repositories;

public interface ILightSensorRepository
{
    Task<LightSensorAggregate?> FindAsync(SensorId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LightSensorAggregate>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(LightSensorAggregate sensor, CancellationToken cancellationToken = default);
}
