using System.ComponentModel.DataAnnotations;

namespace CinemaMvc.Models;

public class MembershipType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du type d'abonnement est obligatoire.")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La remise doit être comprise entre 0 et 100 %.")]
    public int DiscountPercent { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
