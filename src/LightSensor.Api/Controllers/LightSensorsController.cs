using LightSensor.Application.Commands.TurnOffLight;
using LightSensor.Application.Commands.TurnOnLight;
using LightSensor.Application.Queries.GetAllSensors;
using LightSensor.Application.Queries.GetSensorState;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LightSensor.Api.Controllers;

[ApiController]
[Route("api/sensors")]
public class LightSensorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LightSensorsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Lists all registered sensors with their current state.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllSensorsQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>Gets the current state, color, and total on-duration for a sensor.</summary>
    [HttpGet("{sensorId}")]
    public async Task<IActionResult> Get(string sensorId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(new GetSensorStateQuery(sensorId), cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { ex.Message });
        }
    }

    /// <summary>Turns the light on.</summary>
    [HttpPost("{sensorId}/turn-on")]
    public async Task<IActionResult> TurnOn(string sensorId, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new TurnOnLightCommand(sensorId), cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { ex.Message });
        }
    }

    /// <summary>Turns the light off.</summary>
    [HttpPost("{sensorId}/turn-off")]
    public async Task<IActionResult> TurnOff(string sensorId, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new TurnOffLightCommand(sensorId), cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { ex.Message });
        }
    }
}
