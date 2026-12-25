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
    Task<int> CreateForAccountAsync(string name, string email);
    Task<bool> DeleteAsync(int id);
}
