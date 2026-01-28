using System;

namespace UniversityEventManagement.Models
{
    public class Admin : User
    {
        public Admin(int id, string username, string email)
            : base(id, username, email, "Admin")
        {
        }

        public override void DisplayDashboard()
        {
            Console.WriteLine("Redirected to Admin Panel");
        }
    }
}
