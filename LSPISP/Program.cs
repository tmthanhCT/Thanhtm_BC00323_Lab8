namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPaymentMethod paymentMethod = new CreditCardPayment();
            ILogger logger = new FileLogger();
            INontifier nontifier = new EmailNotifier();
            
            PaymentService paymentService = new PaymentService(logger, nontifier);
            paymentService.ProcessPayment(100.00m);
        }
    }
}
