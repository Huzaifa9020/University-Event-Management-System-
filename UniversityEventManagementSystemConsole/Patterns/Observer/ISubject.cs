using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Observer
{
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(Event evnt);
    }
}
