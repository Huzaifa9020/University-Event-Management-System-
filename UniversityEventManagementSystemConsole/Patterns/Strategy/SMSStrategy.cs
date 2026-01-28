using System;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Strategy
{
    public class SMSStrategy : INotificationStrategy
    {
        public void SendNotification(Notification notification)
        {
            Console.WriteLine($"[SMS] Sent to UserID {notification.UserId}: {notification.Message}");
        }
    }
}
