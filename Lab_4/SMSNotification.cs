using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class SMSNotification : INotificationService
    {
        public void SendNotification(string message)
        {
            Console.WriteLine("SMS Notification: " + message);
        }
    }
}
