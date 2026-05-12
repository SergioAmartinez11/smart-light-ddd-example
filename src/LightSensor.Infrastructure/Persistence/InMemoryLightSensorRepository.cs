using System.Collections.Concurrent;
using LightSensor.Domain.Aggregates;
using LightSensor.Domain.Repositories;
using LightSensor.Domain.ValueObjects;

namespace LightSensor.Infrastructure.Persistence;

public class InMemoryLightSensorRepository : ILightSensorRepository
{
    private readonly ConcurrentDictionary<string, LightSensorAggregate> _store = new();

    public Task<LightSensorAggregate?> FindAsync(SensorId id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id.Value, out var sensor);
        return Task.FromResult(sensor);
    }

    public Task<IReadOnlyList<LightSensorAggregate>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LightSensorAggregate> result = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(result);
    }

    public Task SaveAsync(LightSensorAggregate sensor, CancellationToken cancellationToken = default)
    {
        _store[sensor.Id.Value] = sensor;
        return Task.CompletedTask;
    }
}
