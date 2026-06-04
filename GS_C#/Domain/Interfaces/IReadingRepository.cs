using GS_C_.Domain.Entities;

namespace GS_C_.Domain.Interfaces
{
    public interface IReadingRepository : IRepository<SensorReading>
    {
        Task<IEnumerable<SensorReading>> GetByFarmAndPeriodAsync(int farmId, DateTime start, DateTime end);
        Task<IEnumerable<SensorReading>> GetAlertsAsync(int farmId);
    }
}
