using System.Text.Json;
using LightSensor.Application.Commands.ProcessTelemetry;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace LightSensor.Infrastructure.Messaging;

public class RabbitMqTelemetryConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqTelemetryConsumer> _logger;

    private const string QueueName = "sensor-telemetry";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public RabbitMqTelemetryConsumer(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<RabbitMqTelemetryConsumer> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMq:Host"] ?? "localhost",
            Port = _configuration.GetValue<int>("RabbitMq:Port", 5672),
            UserName = _configuration["RabbitMq:Username"] ?? "guest",
            Password = _configuration["RabbitMq:Password"] ?? "guest"
        };

        using var connection = await factory.CreateConnectionAsync(stoppingToken);
        using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = JsonSerializer.Deserialize<TelemetryMessage>(body, JsonOptions);

                if (message is null)
                {
                    _logger.LogWarning("Received null or undeserializable telemetry message.");
                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
                    return;
                }

                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                await mediator.Send(new ProcessTelemetryCommand(
                    message.SensorId,
                    message.State,
                    message.Color.R,
                    message.Color.G,
                    message.Color.B,
                    message.Timestamp), stoppingToken);

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                _logger.LogInformation("Telemetry processed for sensor {SensorId}", message.SensorId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process telemetry message.");
                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        // Keep the service alive until cancellation is requested
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
