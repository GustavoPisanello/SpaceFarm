using GS_C_.Domain.Entities;

namespace GS_C_.Domain.Interfaces
{
    public interface ISatelliteRepository : IRepository<Satellite>
    {
        Task<IEnumerable<Satellite>> GetActivesAsync();

        Task<Satellite?> GetSensorAsync(int satelliteId);
    }
}
