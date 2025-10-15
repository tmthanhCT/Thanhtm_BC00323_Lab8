using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaypalPayment: IPaymentMethod
    {
        public string Name => "PayPal";

        public void Pay(decimal amount)
        {
            ProcessPaypalPayment(amount);
        }
        public void ProcessPaypalPayment(decimal amount)
        {
            Console.WriteLine($"Processing PayPal payment of {amount}");
        }
    }
}
