using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Domain.Entities;
using ScootyShop.Persistence.DataBase;
using Microsoft.EntityFrameworkCore;
using ScootyShop.Domain.Enums;
namespace ScootyShop.Persistence.Repositories;

public class ScooterSpecRepository: IScooterSpecRepository
{
    private readonly ApplicationDbContext _applicationDbContext;
    public ScooterSpecRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<bool> AddScooterSpecAsync(ScooterSpec scooterSpec)
    {
        await _applicationDbContext.ScooterSpecs.AddAsync(scooterSpec);
        var result = await _applicationDbContext.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteScooterSpecAsync(ScooterSpec scooterSpec)
    {
        _applicationDbContext.ScooterSpecs.Remove(scooterSpec);
        var result = await _applicationDbContext.SaveChangesAsync();
        return result > 0;
    }

    public async Task<List<ScooterSpec>> GetAllScooterSpecsAsync()
    {
        return await _applicationDbContext.ScooterSpecs.ToListAsync();
    }

    public async Task<ScooterSpec?> GetScooterSpecByIdAsync(Guid id)
    {
        return await _applicationDbContext.ScooterSpecs.FindAsync(id);
    }

    public async Task<bool> UpdateScooterSpecAsync(ScooterSpec scooterSpec)
    {
        var existingScooterSpec = await _applicationDbContext.ScooterSpecs.FindAsync(scooterSpec.Id);
        if (existingScooterSpec == null) return false;
        _applicationDbContext.Entry(existingScooterSpec).CurrentValues.SetValues(scooterSpec);
        var result = await _applicationDbContext.SaveChangesAsync();
        return result > 0;
    }

    public async Task<ScooterSpec?> GetScooterSpecByScooterAndBatteryAsync(Guid scooterId, BatteryType batteryType)
    {
        return await _applicationDbContext.ScooterSpecs
            .FirstOrDefaultAsync(x => x.ScooterId == scooterId && x.BatteryType == batteryType);
    }
}
