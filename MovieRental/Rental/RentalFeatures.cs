using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.PaymentProviders;

namespace MovieRental.Rental
{
	public class RentalFeatures : IRentalFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		public RentalFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}

		//TODO: make me async :(
		public async Task Save(Rental rental)
		{
           
            IPaymentProvider provider = rental.PaymentMethod.ToLower() switch
            {
                "paypal" => new PayPalProvider(),
                "mbway" => new MbWayProvider(),
                _ => throw new Exception("Método de pagamento não suportado.Escolha entre mbway ou paypal")
            };


            bool isPaid = await provider.ProcessPayment((decimal)rental.Price);

           
            if (!isPaid)
            {
                
                throw new Exception("O pagamento falhou.Por favor tente de novo!");
            }

            if (rental.Movie != null)
            {
                _movieRentalDb.Movies.Attach(rental.Movie);
            }

            if (rental.Customer != null)
            {
                _movieRentalDb.Customer.Attach(rental.Customer);
            }

            _movieRentalDb.Rentals.Add(rental);
            await _movieRentalDb.SaveChangesAsync();

        }

		//TODO: finish this method and create an endpoint for it
		public async Task<IEnumerable<Rental>> GetRentalsByCustomerName(string customerName)
		{
            return await _movieRentalDb.Rentals
        .Where(r => r.CustomerName.Contains(customerName))
        .ToListAsync();
        }

	}
}
