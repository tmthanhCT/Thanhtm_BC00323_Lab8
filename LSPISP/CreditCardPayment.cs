using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class CreditCardPayment : IPaymentMethod
    {
        public string Name => "Credit Card";

        public void Pay(decimal amount)
        {
            ProcessCreditCardPayment(amount);
        }

        public void ProcessCreditCardPayment(decimal amount)
        {
            Console.WriteLine($"Processing credit card payment of {amount}");
        }
    }
}
