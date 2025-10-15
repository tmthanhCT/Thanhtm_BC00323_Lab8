using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class EmailNontifier: INontifier
    {
        public void Notify(string message)
        {
            SendEmailNotification(message);
        }
        public void SendEmailNotification(string message)
        {
            Console.WriteLine($"Sending email notification: {message}");
        }
    }
}
