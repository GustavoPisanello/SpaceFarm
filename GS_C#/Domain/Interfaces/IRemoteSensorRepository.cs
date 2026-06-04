using GS_C_.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GS_C_.Domain.Interfaces
{
    public interface IRemoteSensorRepository : IRepository<RemoteSensor>
    {
        Task<IEnumerable<RemoteSensor>> GetBySatelliteAsync(int satelliteId);
    }
}
