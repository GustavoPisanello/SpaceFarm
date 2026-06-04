using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Exceptions;

namespace GS_C_.Application.Services
{
    public class MonitorService : BaseService, IMonitorService
    {
        private readonly IReadingRepository _readingRepo;
        private readonly IAlertRepository _alertRepo;
        private readonly ISatelliteRepository _satelliteRepo;

        public MonitorService(IReadingRepository readingRepo, IAlertRepository alertRepo, ISatelliteRepository satelliteRepo, ILogger<MonitorService> logger) : base(logger)
        {
            _readingRepo = readingRepo;
            _alertRepo = alertRepo;
            _satelliteRepo = satelliteRepo;
        }

        public override async Task<bool> validateEntity(int id)
        {
            var reading = await _readingRepo.GetByIdAsync(id);
            return reading is not null;
        }

        public async Task<SensorReading> RegisterReadingAsync(int farmId, int sensorId, double value)
        {
            if (farmId <= 0 || sensorId <= 0) throw new AppException("IDs de fazenda e sensor devem ser maiores que zero.");

            LogInfo($"Registrando leitura — Fazenda {farmId}, Sensor {sensorId}, Valor {value}");

            var leitura = new SensorReading(farmId, sensorId, value);
            await _readingRepo.AddAsync(leitura);

            var sensor = await _satelliteRepo.GetByIdAsync(sensorId);

            return leitura;
        }

        public async Task<IEnumerable<Alert>> GetActiveAlertsAsync()
        {
            return await _alertRepo.GetUnresolvedAsync();
        }

        public async Task<IEnumerable<SensorReading>> GetHistoryAsync(int farmId, DateTime start, DateTime end)
        {
            LogInfo($"Buscando histórico - Fazenda {farmId} de {start:0} até {end:0}");
            return await _readingRepo.GetByFarmAndPeriodAsync(farmId, start, end);
        }

        public async Task ResolveAlertAsync(int alertId)
        {
            var alert = await _alertRepo.GetByIdAsync(alertId);
            if (alert is null) throw new KeyNotFoundException($"Alerta {alertId} não encontrado.");

            if (alert.isResolved) throw new AppException($"Alerta {alertId} já foi resolvido anteriormente.");

            alert.Resolve();
            await _alertRepo.UpdateAsync(alert);
            LogInfo($"Alerta {alertId} resolvido às {DateTime.UtcNow:O}.");
        }
    }
}
