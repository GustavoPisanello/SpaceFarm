using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Data;
using GS_C_.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Repositories
{
    public class SatelliteRepository : ISatelliteRepository
    {
        private readonly AppDbContext _context;

        public SatelliteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Satellite>> GetAllAsync() => await _context.Satellites.ToListAsync();

        public async Task<Satellite?> GetByIdAsync(int id) => await _context.Satellites.FindAsync(id);

        public async Task AddAsync(Satellite satellite) 
        {
            await _context.Satellites.AddAsync(satellite);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Satellite satellite)
        {
            _context.Satellites.Update(satellite);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(int id)
        {
            var satellite = await GetByIdAsync(id);
            if (satellite is not null)
            {
                _context.Satellites.Remove(satellite);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Satellite>> GetActivesAsync() => await _context.Satellites
            .Where(s => s.Active)
            .ToListAsync();

        public async Task<Satellite?> GetSensorAsync(int satelliteId) => await _context.Satellites
            .Include(s => s.Sensors)
            .FirstOrDefaultAsync(s => s.Id == satelliteId);
    }
}
