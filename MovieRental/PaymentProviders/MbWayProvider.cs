namespace MovieRental.PaymentProviders
{
    public class MbWayProvider : IPaymentProvider
    {
        public Task<bool> ProcessPayment(decimal amount)
        {

            bool success = amount > 0;
            return Task.FromResult(success);
        }

    }
}
   

