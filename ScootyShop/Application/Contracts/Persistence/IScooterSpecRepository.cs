using ScootyShop.Domain.Entities;
using ScootyShop.Domain.Enums;

namespace ScootyShop.Application.Contracts.Persistence;

public interface IScooterSpecRepository
{
    public Task<bool> AddScooterSpecAsync(ScooterSpec scooterSpec);
    public Task<List<ScooterSpec>> GetAllScooterSpecsAsync();
    public Task<ScooterSpec?> GetScooterSpecByIdAsync(Guid id);
    public Task<bool> UpdateScooterSpecAsync(ScooterSpec scooterSpec);
    public Task<bool> DeleteScooterSpecAsync(ScooterSpec scooterSpec);
    Task<ScooterSpec?> GetScooterSpecByScooterAndBatteryAsync(Guid scooterId, BatteryType batteryType);
}
