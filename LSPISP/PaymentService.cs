using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaymentService
    {
        private readonly ILogger _logger;
        private readonly INontifier _nontifier;
        public PaymentService(ILogger logger, INontifier nontifier)
        {
            _logger = logger;
            _nontifier = nontifier;
        }
        public void ProcessPayment(decimal amount)
        {
            _logger.Log($"Processing payment of {amount}");
            _nontifier.Notify($"Payment of {amount} processed successfully.");
        }
    }
}
