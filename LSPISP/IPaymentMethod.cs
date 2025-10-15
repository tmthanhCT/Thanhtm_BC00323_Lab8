using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public interface IPaymentMethod
    {
        string Name { get; }

        void Pay(decimal amount);
    }
}
