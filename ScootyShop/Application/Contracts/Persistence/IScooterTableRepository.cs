using ScootyShop.Domain.Entities;

namespace ScootyShop.Application.Contracts.Persistence;

public interface IScooterTableRepository
{
    public Task<bool> AddScooterTableAsync(ScooterTable scooterTable, CancellationToken cancellationToken);
    public Task<List<ScooterTable>> GetAllScooterTablesAsync( );
    public Task<ScooterTable?> GetScooterTableByIdAsync(Guid id);
    public Task<bool> UpdateScooterTableAsync(ScooterTable scooterTable);
    public Task<bool> DeleteScooterTableAsync(Guid id);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken);
    Task SaveChangesAsync();
}
