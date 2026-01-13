namespace MovieRental.Rental;

public interface IRentalFeatures
{
	Task Save(Rental rental);
	Task<IEnumerable<Rental>> GetRentalsByCustomerName(string customerName);
}