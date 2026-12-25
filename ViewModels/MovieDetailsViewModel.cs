using CinemaMvc.Models;

namespace CinemaMvc.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double? AverageRating { get; set; }
    public List<Customer> Customers { get; set; } = new();
}
