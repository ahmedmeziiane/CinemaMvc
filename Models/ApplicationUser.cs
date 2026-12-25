using Microsoft.AspNetCore.Identity;

namespace CinemaMvc.Models;

public class ApplicationUser : IdentityUser
{
    public string City { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
}
