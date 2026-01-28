using System;

namespace UniversityEventManagement.Models
{
    public class Organizer : User
    {
        public Organizer(int id, string username, string email)
            : base(id, username, email, "Organizer")
        {
        }

        public override void DisplayDashboard()
        {
            Console.WriteLine("Redirected to Organizer Dashboard");
        }
    }
}
