namespace CinemaMvc.ViewModels;

public class CustomerListItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MembershipTypeName { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
}
