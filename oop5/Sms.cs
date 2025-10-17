using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    internal class Sms : INotificationService1
    {
        public void SendNotification(string to, string message)
        {
            Console.WriteLine($"SMS sent to {to}: {message}");
        }
    }
}
