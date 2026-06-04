using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Repositories
{
    public class AlertRepository: IAlertRepository
    {
        private readonly AppDbContext _context;

        public AlertRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Alert>> GetAllAsync() => await _context.Alerts.ToListAsync();

        public async Task<Alert?> GetByIdAsync(int id) => await _context.Alerts.FindAsync(id);

        public async Task AddAsync(Alert Alert)
        {
            await _context.Alerts.AddAsync(Alert);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Alert Alert)
        {
            _context.Alerts.Update(Alert);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(int id)
        {
            var alert = await GetByIdAsync(id);
            if (alert is not null)
            {
                _context.Alerts.Remove(alert);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Alert>> GetUnresolvedAsync() => await _context.Alerts
            .Where(a => !a.isResolved)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();

        public async Task<IEnumerable<Alert>> GetByReadingAsync(int readingId) => await _context.Alerts
            .Where(a => a.ReadingId == readingId)
            .ToListAsync();
    }
}