using GS_C_.Domain.Entities;
using GS_C_.Domain.Enums;
using GS_C_.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SatelliteController : ControllerBase
    {
        private readonly ISatelliteRepository _satelliteRepo;
        private readonly ILogger<SatelliteController> _logger;

        public SatelliteController(ISatelliteRepository satelliteRepo,  ILogger<SatelliteController> logger)
        {
            _satelliteRepo = satelliteRepo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var satellites = await _satelliteRepo.GetAllAsync();
            return Ok(satellites);
        }

        [HttpGet("actives")]
        public async Task<IActionResult> GetActives()
        {
            var actives = await _satelliteRepo.GetActivesAsync();
            return Ok(actives);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("ID Inválido");

            var satellite = await _satelliteRepo.GetSensorAsync(id);

            if (satellite is null) return NotFound($"Satélite {id} não encontrado.");

            var routeDescription = satellite.OrbitType switch
            {
                OrbitType.LowEarth => "LEO - até 2.000Km",
                OrbitType.MediumEarth => "MEO - entre 2.000 e 35.786Km",
                OrbitType.Geostationary => "GEO - mais que 35.786Km",
                _ => "Órbita desconhecida"

            };

            return Ok(new
            {
                Satellite = satellite,
                RouteDescription = routeDescription,
                AgeInDays = satellite.CalculateAgeInDays(),
                Description = satellite.getDescription(),
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Satellite satellite)
        {
            if (satellite is null) return BadRequest("Dados de satélite inválidos");

            await _satelliteRepo.AddAsync(satellite);

            return CreatedAtAction(nameof(GetById), new { id = satellite.Id }, satellite);
        }
    }
}
