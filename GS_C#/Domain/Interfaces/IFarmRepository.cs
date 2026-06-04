using GS_C_.Domain.Entities;

namespace GS_C_.Domain.Interfaces
{
    public interface IFarmRepository : IRepository<Farm>
    {
        Task<IEnumerable<Farm>> GetByOwnerAsync(string owner);

        Task<IEnumerable<SensorReading>> GetReadingsAsync(int farmId);
    }
}
