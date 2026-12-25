using CinemaMvc.Models;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<List<CustomerListItemViewModel>> GetProjectionAsync();
    Task<List<Customer>> GetChoicesAsync();
    Task<List<MembershipType>> GetMembershipsAsync();
    Task<bool> MembershipExistsAsync(int id);
    Task CreateAsync(Customer customer);
}
