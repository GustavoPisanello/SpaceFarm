using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Repositories
{
    public class ReadingRepository : IReadingRepository
    {
        private readonly AppDbContext _context;

        public ReadingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SensorReading>> GetAllAsync() => await _context.Readings.ToListAsync();

        public async Task<SensorReading?> GetByIdAsync(int id) => await _context.Readings.FindAsync(id);

        public async Task AddAsync(SensorReading reading)
        {
            await _context.Readings.AddAsync(reading);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SensorReading reading)
        {
            _context.Readings.Update(reading);
            await _context.SaveChangesAsync();
        } 

        public async Task RemoveAsync(int id)
        {
            var reading = await GetByIdAsync(id);

            if (reading is not null)
            {
                _context.Readings.Remove(reading);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<SensorReading>> GetByFarmAndPeriodAsync(int farmId, DateTime start, DateTime end) => await _context.Readings
            .Where(r => r.FarmId == farmId
                    && r.Timestamp >= start
                    && r.Timestamp <= end)
            .OrderBy(r => r.Timestamp)
            .ToListAsync();
 
        public async Task<IEnumerable<SensorReading>> GetAlertsAsync(int farmId) => await _context.Readings
            .Where(r => r.FarmId == farmId && r.generatedAlert)
            .OrderByDescending(r => r.Timestamp)
            .ToListAsync();
    }
}
