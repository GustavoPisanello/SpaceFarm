using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorController: ControllerBase
    {
        private readonly ISatelliteRepository _satelliteRepo;
        private readonly ILogger<SensorController> _logger;

        public SensorController(ISatelliteRepository sateliteRepo, ILogger<SensorController> logger)
        {
            _satelliteRepo = sateliteRepo;
            _logger = logger;
        }

        [HttpGet("{satelliteId}/sensors")]
        public async Task<IActionResult> GetBySatellite(int satelliteId)
        {
            if (satelliteId <= 0) return BadRequest("ID Inválido.");

            var satellite = await _satelliteRepo.GetSensorAsync(satelliteId);

            if (satellite is null) return NotFound($"Satélite {satelliteId} não encontrado.");

            return Ok(satellite.Sensors);
        }

        [HttpPost("{satelliteId}/sensors")]
        public async Task<IActionResult> AddSensor(int satelliteId, [FromBody] RemoteSensor sensor)
        {
            if (sensor is null) return BadRequest("Dados do sensor inválidos.");

            sensor.SatelliteId = satelliteId;

            var satellite = await _satelliteRepo.GetSensorAsync(satelliteId);

            if (satellite is null) return NotFound($"Satélite {satelliteId} não encontrado.");

            satellite.AddSensor(sensor);
            await _satelliteRepo.UpdateAsync(satellite);

            return CreatedAtAction(nameof(GetBySatellite), new { satelliteId }, sensor);
        }
    }
}