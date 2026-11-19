using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Domain.Entities;
using ScootyShop.Persistence.DataBase;
using Microsoft.EntityFrameworkCore;
namespace ScootyShop.Persistence.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly ApplicationDbContext _applicationDbContext;
    public ContactRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<bool> AddContactAsync(Contact contact , CancellationToken cancellationToken)
    {
        await _applicationDbContext.Contacts.AddAsync(contact, cancellationToken);
        var result = await _applicationDbContext.SaveChangesAsync(cancellationToken);
        return result > 0;
    }

    public async Task<bool> DeleteContactAsync(Guid id)
    {
        var contact = await _applicationDbContext.Contacts.FindAsync(id);
        if (contact == null) return false;
        _applicationDbContext.Contacts.Remove(contact);
        var result = await _applicationDbContext.SaveChangesAsync();
        return result > 0;
    }

    public async Task<List<Contact>> GetAllContactsAsync()
    {
        return await _applicationDbContext.Contacts.ToListAsync();
    }

    public async Task<Contact?> GetContactByIdAsync(Guid id)
    {
        return await _applicationDbContext.Contacts.FindAsync(id);
    }

   

    //public async Task<bool> UpdateContactAsync(Contact contact)
    //{
    //    var existingContact = await _applicationDbContext.Contacts.FindAsync(contact.Id);
    //    if (existingContact == null) return false;
    //    _applicationDbContext.Entry(existingContact).CurrentValues.SetValues(contact);
    //    var result = await _applicationDbContext.SaveChangesAsync();
    //    return result > 0;
    //}



}
