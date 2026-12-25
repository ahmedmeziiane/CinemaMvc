using System.ComponentModel.DataAnnotations;

namespace CinemaMvc.Models;

public class Rental
{
    public int Id { get; set; }
    // Logical reference only: Movies live in the separate catalog database.
    public int MovieId { get; set; }

    [Required]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime RentedAt { get; set; }
}
