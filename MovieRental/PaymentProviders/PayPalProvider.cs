namespace MovieRental.PaymentProviders
{
    public class PayPalProvider : IPaymentProvider
    {
        public Task<bool> Pay(double price)
        {
            //ignore this implementation
            return Task.FromResult(true);
        }

        public Task<bool> ProcessPayment(decimal price)
        {
            throw new NotImplementedException();
        }

    }
}
