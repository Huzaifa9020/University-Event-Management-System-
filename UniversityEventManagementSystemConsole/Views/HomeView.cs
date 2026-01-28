using System;
using UniversityEventManagement.Controllers;
using UniversityEventManagement.Models;
using UniversityEventManagement.Views;
using UniversityEventManagement.Patterns.Observer; // <- needed

namespace UniversityEventManagement.Views
{
    public class HomeView
    {
        private readonly AuthController _authController = new AuthController();

        // Add EventSubject field
        private readonly EventSubject _eventSubject = new EventSubject();

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== UNIVERSITY EVENT MANAGEMENT SYSTEM ====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register();
                        break;
                    case "2":
                        Login();
                        break;
                    case "3":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void Register()
        {
            Console.Clear();
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            Console.Write("Role (Student/Organizer): ");
            string role = Console.ReadLine();

            _authController.Register(username, email, password, role);

            // Attach student to EventSubject if role is Student
            if (role == "Student")
            {
                User student = _authController.Login(username, password); // get created user
                _eventSubject.Attach((Student)student);
            }

            Console.ReadKey();
        }

        private void Login()
        {
            Console.Clear();
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User user = _authController.Login(username, password);

            if (user != null)
            {
                RedirectUser(user);
            }

            Console.ReadKey();
        }

        private void RedirectUser(User user)
        {
            Console.Clear();
            user.DisplayDashboard();

            switch (user.Role)
            {
                case "Student":
                    new StudentDashboard((Student)user).Show();
                    break;
                case "Organizer":
                    // Pass EventSubject here
                    new OrganizerDashboard(user, _eventSubject).Show();
                    break;
                case "Admin":
                    new AdminPanel(user).Show();
                    break;
            }
        }
    }
}
