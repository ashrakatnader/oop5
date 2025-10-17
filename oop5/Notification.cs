using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    internal class Notification : INotificationService1
    {
        public void SendNotification(string to, string message)
        {
            Console.WriteLine($"Push Notification sent to {to}: {message}");
        }
    }
}
