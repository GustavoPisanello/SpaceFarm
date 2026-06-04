using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Exceptions;

namespace GS_C_.Application.Services
{
    public class MonitorService : BaseService, IMonitorService
    {
        private readonly IReadingRepository _readingRepo;
        private readonly IAlertRepository _alertRepo;
        private readonly IFarmRepository _farmRepo;
        private readonly IRemoteSensorRepository _remoteSensorRepo;

        public MonitorService(IReadingRepository readingRepo, IAlertRepository alertRepo, ILogger<MonitorService> logger, IFarmRepository farmRepo, IRemoteSensorRepository remoteSensorRepo) : base(logger)
        {
            _readingRepo = readingRepo;
            _alertRepo = alertRepo;
            _farmRepo = farmRepo;
            _remoteSensorRepo = remoteSensorRepo;
        }

        public override async Task<bool> validateEntity(int id)
        {
            var reading = await _readingRepo.GetByIdAsync(id);
            return reading is not null;
        }

        public async Task<SensorReading> RegisterReadingAsync(int farmId, int sensorId, double value)
        {
            if (farmId <= 0 || sensorId <= 0) throw new AppException("IDs de fazenda e sensor devem ser maiores que zero.");

            var farm = await _farmRepo.GetByIdAsync(farmId);
            if (farm is null) throw new KeyNotFoundException($"Fazenda {farmId} não encontrada.");

            var sensor = await _remoteSensorRepo.GetByIdAsync(sensorId);
            if (sensor is null) throw new KeyNotFoundException($"Sensor {sensorId} não encontrado");

            LogInfo($"Registrando leitura — Fazenda {farmId}, Sensor {sensorId}, Valor {value}");

            var reading = new SensorReading(farmId, sensorId, value);
            await _readingRepo.AddAsync(reading);

            if (sensor.IsOutOfBounds(value))
            {
                reading.TriggerAlert();
                await _readingRepo.UpdateAsync(reading);

                var message = $"Valor {value} fora do limite [{sensor.MinLimit} - {sensor.MaxLimit}] " +
                              $"para o sensor {sensor.Name} na fazenda {farm.Name}.";

                var alert = new Alert(reading.Id, message);
                await _alertRepo.AddAsync(alert);
            }

            return reading;
        }

        public async Task<IEnumerable<Alert>> GetActiveAlertsAsync()
        {
            return await _alertRepo.GetUnresolvedAsync();
        }

        public async Task<IEnumerable<SensorReading>> GetHistoryAsync(int farmId, DateTime start, DateTime end)
        {
            LogInfo($"Buscando histórico - Fazenda {farmId} de {start:O} até {end:O}");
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
