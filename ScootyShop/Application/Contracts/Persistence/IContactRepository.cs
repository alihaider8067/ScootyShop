using ScootyShop.Domain.Entities;
namespace ScootyShop.Application.Contracts.Persistence;

public interface IContactRepository
{
    public Task<bool> AddContactAsync(Contact contact , CancellationToken cancellationToken);

    public Task<List<Contact>> GetAllContactsAsync();

    public Task<Contact?> GetContactByIdAsync(Guid id);

    //public Task<bool> UpdateContactAsync(Contact contact);

    public Task<bool> DeleteContactAsync(Guid id);
   
}
