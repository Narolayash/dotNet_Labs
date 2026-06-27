using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class EmailNotification : INotificationService
    {
        public void SendNotification(string message)
        {
            Console.WriteLine("Email Notification: " + message);
        }
    }
}
