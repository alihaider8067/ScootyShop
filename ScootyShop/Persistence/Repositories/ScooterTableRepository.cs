using Microsoft.EntityFrameworkCore;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Domain.Entities;
using ScootyShop.Persistence.DataBase;
namespace ScootyShop.Persistence.Repositories;

public class ScooterTableRepository: IScooterTableRepository
{
    private readonly ApplicationDbContext _applicationDbContext;
    public ScooterTableRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<bool> AddScooterTableAsync(ScooterTable scooterTable, CancellationToken cancellationToken)
    {
        await _applicationDbContext.ScooterTables.AddAsync(scooterTable, cancellationToken);
        var result = await _applicationDbContext.SaveChangesAsync(cancellationToken);
        return result > 0;
    }

    public async Task<bool> DeleteScooterTableAsync(Guid id)
    {
        var scooterTable = await _applicationDbContext.ScooterTables.FindAsync(id);
        if (scooterTable == null) return false;

        _applicationDbContext.ScooterTables.Remove(scooterTable);

        var result = await _applicationDbContext.SaveChangesAsync();
        Console.WriteLine($"Deleting : {id}");
        return result > 0;
    }

    public async Task<List<ScooterTable>> GetAllScooterTablesAsync()
    {
        return await _applicationDbContext.ScooterTables.ToListAsync();
    }

    public async Task<ScooterTable?> GetScooterTableByIdAsync(Guid id)
    {
        return await _applicationDbContext.ScooterTables.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateScooterTableAsync(ScooterTable scooterTable)
    {
        var existingScooterTable = await _applicationDbContext.ScooterTables.FindAsync( scooterTable.Id);
        if (existingScooterTable == null) return false;
        _applicationDbContext.Entry(existingScooterTable).CurrentValues.SetValues(scooterTable);
        var result = await _applicationDbContext.SaveChangesAsync();
        return result > 0;
    }

    public async Task SaveChangesAsync()
    {
        await _applicationDbContext.SaveChangesAsync();
    }
    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken)
    {
        return _applicationDbContext.ScooterTables.AnyAsync(s => s.Slug == slug, cancellationToken);
    }

 


}
