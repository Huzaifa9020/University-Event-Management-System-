using System;
using UniversityEventManagement.Models;
using UniversityEventManagement.Patterns.Observer;

namespace UniversityEventManagement.Models
{
    public class Student : User, IObserver
    {
        public Student(int id, string username, string email)
            : base(id, username, email, "Student")
        {
        }

        public override void DisplayDashboard()
        {
            Console.WriteLine("Redirected to Student Dashboard");
        }

        // Observer method
        public void Update(Event evnt)
        {
            Console.WriteLine($"[Notification] New Event Created: {evnt.Title} on {evnt.EventDate.ToShortDateString()} at {evnt.Venue}");
        }
    }
}
