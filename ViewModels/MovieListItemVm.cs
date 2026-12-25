namespace CinemaMvc.ViewModels;

public record MovieListItemVm(int Id, string Name, string GenreName, bool IsAvailable);
public record GenreCountVm(Guid GenreId, string GenreName, int Count);
public record RentalHistoryVm(int RentalId, string MovieName, DateTime RentedAt);
public record RentalDetailsVm(int RentalId, int MovieId, string MovieName, DateTime RentedAt);
public record MostRentedMovieVm(int MovieId, string MovieName, int Count);
public record CustomerRentalCountVm(int CustomerId, string CustomerName, int Count);
