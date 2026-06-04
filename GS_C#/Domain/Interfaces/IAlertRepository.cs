using GS_C_.Domain.Entities;

namespace GS_C_.Domain.Interfaces
{
    public interface IAlertRepository: IRepository<Alert>
    {
        Task<IEnumerable<Alert>> GetUnresolvedAsync();
        Task<IEnumerable<Alert>> GetByReadingAsync(int readingId);
    }
}
