using GS_C_.Domain.Entities;

namespace GS_C_.Domain.Interfaces
{
    public interface IMonitorService
    {
        Task<SensorReading> RegisterReadingAsync(int farmIdm, int sensorId, double value);

        Task<IEnumerable<Alert>> GetActiveAlertsAsync();

        Task<IEnumerable<SensorReading>> GetHistoryAsync(int farmId, DateTime start, DateTime end);

        Task ResolveAlertAsync(int alertId);
    }
}
