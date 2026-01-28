using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Observer
{
    public interface IObserver
    {
        void Update(Event evnt);
    }
}
