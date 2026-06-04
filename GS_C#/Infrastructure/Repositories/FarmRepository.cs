using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Repositories
{
    public class FarmRepository : IFarmRepository
    {
        private readonly AppDbContext _context;

        public FarmRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Farm>> GetAllAsync() => await _context.Farms.ToListAsync();

        public async Task<Farm?> GetByIdAsync(int id) => await _context.Farms.FindAsync(id);

        public async Task AddAsync(Farm farm)
        {
            await _context.Farms.AddAsync(farm);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Farm farm)
        {
            _context.Farms.Update(farm);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(int id)
        {
            var farm = await GetByIdAsync(id);
            if (farm is not null)
            {
                _context.Farms.Remove(farm);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Farm>> GetByOwnerAsync(string ownerName) => await _context.Farms
            .Where(f => f.Owner.ToLower() == ownerName.ToLower())
            .ToListAsync();

        public async Task<IEnumerable<SensorReading>> GetReadingsAsync(int farmId) => await _context.Readings
            .Where(r => r.FarmId == farmId)
            .OrderByDescending(r => r.Timestamp)
            .ToListAsync();
       
    }
}
