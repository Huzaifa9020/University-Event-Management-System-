using System.Collections.Generic;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Observer
{
    public class EventSubject : ISubject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer) => _observers.Add(observer);

        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void Notify(Event evnt)
        {
            foreach (var observer in _observers)
            {
                observer.Update(evnt);
            }
        }
    }
}
