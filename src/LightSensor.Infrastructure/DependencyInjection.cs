using LightSensor.Domain.Repositories;
using LightSensor.Infrastructure.Messaging;
using LightSensor.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LightSensor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ILightSensorRepository, InMemoryLightSensorRepository>();
        services.AddHostedService<RabbitMqTelemetryConsumer>();
        return services;
    }
}
