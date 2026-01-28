using System;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Strategy
{
    public class EmailStrategy : INotificationStrategy
    {
        public void SendNotification(Notification notification)
        {
            Console.WriteLine($"[Email] Sent to UserID {notification.UserId}: {notification.Message}");
        }
    }
}
