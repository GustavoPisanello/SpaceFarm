using GS_C_.Domain.Entities;
using GS_C_.Domain.Interfaces;
using GS_C_.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GS_C_.Infrastructure.Repositories;

public class RemoteSensorRepository : IRemoteSensorRepository
{
    private readonly AppDbContext _context;

    public RemoteSensorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RemoteSensor>> GetAllAsync()
        => await _context.Sensors.ToListAsync();

    public async Task<RemoteSensor?> GetByIdAsync(int id)
        => await _context.Sensors.FindAsync(id);

    public async Task AddAsync(RemoteSensor sensor)
    {
        await _context.Sensors.AddAsync(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RemoteSensor sensor)
    {
        _context.Sensors.Update(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var sensor = await GetByIdAsync(id);
        if (sensor is not null)
        {
            _context.Sensors.Remove(sensor);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveAsync(int id)
    {
        var sensor = await GetByIdAsync(id);
        if (sensor is not null)
        {
            _context.Sensors.Remove(sensor); 
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<RemoteSensor>> GetBySatelliteAsync(int satelliteId)
        => await _context.Sensors
            .Where(s => s.SatelliteId == satelliteId)
            .ToListAsync();
}