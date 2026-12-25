using CinemaMvc.Models;
using CinemaMvc.Repositories;
using CinemaMvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class CustomerService : ICustomerService
{
    private readonly IRentalRepository<Customer> _customers;
    private readonly IRentalRepository<MembershipType> _memberships;

    public CustomerService(IRentalRepository<Customer> customers, IRentalRepository<MembershipType> memberships)
    {
        _customers = customers;
        _memberships = memberships;
    }

    public Task<List<Customer>> GetAllAsync()
    {
        var query = _customers.Query().Include(c => c.MembershipType).OrderBy(c => c.Name);
        Console.WriteLine(query.ToQueryString());
        return query.ToListAsync();
    }

    public Task<List<CustomerListItemViewModel>> GetProjectionAsync()
    {
        var query = _customers.Query().OrderBy(c => c.Name).Select(c => new CustomerListItemViewModel
        {
            Name = c.Name, Email = c.Email, MembershipTypeName = c.MembershipType!.Name,
            DiscountPercent = c.MembershipType.DiscountPercent
        });
        Console.WriteLine(query.ToQueryString());
        return query.ToListAsync();
    }

    public Task<List<Customer>> GetChoicesAsync() => _customers.Query().OrderBy(c => c.Name).ToListAsync();
    public Task<List<MembershipType>> GetMembershipsAsync() => _memberships.Query().OrderBy(m => m.Name).ToListAsync();
    public Task<bool> MembershipExistsAsync(int id) => _memberships.Query().AnyAsync(m => m.Id == id);
    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _customers.SaveChangesAsync();
    }

    public async Task<int> CreateForAccountAsync(string name, string email)
    {
        var standardMembership = await _memberships.Query()
            .Where(m => m.Name == "Standard")
            .Select(m => m.Id)
            .FirstOrDefaultAsync();
        if (standardMembership == 0)
            throw new InvalidOperationException("The default Standard membership is missing.");

        var customer = new Customer
        {
            Name = name,
            Email = email,
            MembershipTypeId = standardMembership
        };
        await _customers.AddAsync(customer);
        await _customers.SaveChangesAsync();
        return customer.Id;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer == null) return false;
        _customers.Remove(customer);
        await _customers.SaveChangesAsync();
        return true;
    }
}
