using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertController : ControllerBase
    {
        private readonly IAlertRepository _alertRepo;
        private readonly ILogger<AlertController> _logger;

        public AlertController(IAlertRepository alertRepo, ILogger<AlertController> logger)
        {
            _alertRepo = alertRepo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var alerts = await _alertRepo.GetAllAsync();
            return Ok(alerts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var alert = await _alertRepo.GetByIdAsync(id);

            if (alert is null)
                return NotFound($"Alerta {id} não encontrado.");

            return Ok(alert);
        }

        [HttpGet("unresolved")]
        public async Task<IActionResult> GetUnresolved()
        {
            var alerts = await _alertRepo.GetUnresolvedAsync();
            return Ok(alerts);
        }

        [HttpGet("reading/{leituraId}")]
        public async Task<IActionResult> GetByReading(int leituraId)
        {
            if (leituraId <= 0)
                return BadRequest("ID de leitura inválido.");

            var alerts = await _alertRepo.GetByReadingAsync(leituraId);
            return Ok(alerts);
        }

        [HttpPatch("{id}/resolve")]
        public async Task<IActionResult> Resolver(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var alert = await _alertRepo.GetByIdAsync(id);

            if (alert is null)
                return NotFound($"Alerta {id} não encontrado.");

            alert.Resolve();
            await _alertRepo.UpdateAsync(alert);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var alert = await _alertRepo.GetByIdAsync(id);

            if (alert is null)
                return NotFound($"Alerta {id} não encontrado.");

            await _alertRepo.RemoveAsync(id);
            return NoContent();
        }
    }
}