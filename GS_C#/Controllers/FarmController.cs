using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]

    public class FarmController : ControllerBase
    {
        private readonly IFarmRepository _farmRepo;
        private readonly ILogger _logger;

        public FarmController(IFarmRepository farmRepo, ILogger<FarmController> logger)
        {
            _farmRepo = farmRepo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var farms = await _farmRepo.GetAllAsync();
            return Ok(farms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("ID Inválido");

            var farm = await _farmRepo.GetByIdAsync(id);

            if (farm is null) return NotFound($"Fazenda {id} não encontrada.");

            return Ok(farm);
        }

        [HttpGet("{id}/readings")]
        public async Task<IActionResult> GetReadings(int id, [FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            var startDate = start ?? DateTime.UtcNow.AddHours(-24);
            var endDate = end ?? DateTime.UtcNow;

            if (startDate >= endDate) return BadRequest("A data de início deve ser anterior à data de fim.");

            var readings = await _farmRepo.GetReadingsAsync(id);

            var result = readings.Where(r => r.Timestamp >= startDate && r.Timestamp <= endDate);

            return Ok(new
            {
                FarmId = id,
                Period = new
                {
                    Start = startDate.ToString("O"),
                    End = startDate.ToString("O")
                },
                totalReadings = result.Count(),
                readings = result
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Farm farm)
        {
            if (farm is null) return BadRequest("Dados da fazenda inválidos.");

            await _farmRepo.AddAsync(farm);

            return CreatedAtAction(nameof(GetById), new { id = farm.Id }, farm);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var farm = await _farmRepo.GetByIdAsync(id);

            if (farm is null) return NotFound($"Fazenda {id} não encontrada.");

            await _farmRepo.RemoveAsync(id);
            return NoContent();
        }
    }
}