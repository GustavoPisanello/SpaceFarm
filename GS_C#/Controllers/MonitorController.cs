using GS_C_.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonitorController : ControllerBase
    {
        private readonly IMonitorService _monitorService;

        public MonitorController(IMonitorService monitorService)
        {
            _monitorService = monitorService;
        }

        [HttpPost("reading")]
        public async Task<IActionResult> RegisterReading([FromQuery] int farmId, [FromQuery] int sensorId, [FromQuery] double value)
        {
            if (farmId <= 0 || sensorId <= 0) return BadRequest("IDs inválidos.");

            var reading = await _monitorService.RegisterReadingAsync(farmId, sensorId, value);
            return CreatedAtAction(nameof(RegisterReading), reading);
        }

        [HttpGet("alerts")]
        public async Task<IActionResult> GetActiveAlerts()
        {
            var alerts = await _monitorService.GetActiveAlertsAsync();
            return Ok(alerts);
        }

        [HttpGet("history/{farmId}")]
        public async Task<IActionResult> GetHistory(int farmId, [FromQuery] DateTime? start, DateTime? end)
        {
            var startDate = start ?? DateTime.UtcNow.AddDays(-7);
            var endDate = end ?? DateTime.UtcNow;

            if (startDate >= endDate) return BadRequest("Período Inválido.");

            var history = await _monitorService.GetHistoryAsync(farmId, startDate, endDate);

            return Ok(new
            {
                FarmId = farmId,
                Start = startDate.ToString("O"),
                End = endDate.ToString("O"),
                ConsultedDays = (endDate - startDate).Days,
                readings = history
            });
        }

        [HttpPatch("alerts/{alertId}/resolve")]
        public async Task<IActionResult> ResolveAlert(int alertId)
        {
            if (alertId <= 0) return BadRequest("Id de Alerta inválido.");

            await _monitorService.ResolveAlertAsync(alertId);
            return NoContent();
        }
    }
}
