using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Strategy
{
    public interface INotificationStrategy
    {
        void SendNotification(Notification notification);
    }
}
