namespace MovieRental.PaymentProviders
{
    public interface IPaymentProvider 
    {
        Task<bool> ProcessPayment(decimal price);
    }
}
