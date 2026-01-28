using System;
using UniversityEventManagement.Controllers;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Views
{
    public class AdminPanel
    {
        private readonly Admin _admin;
        private readonly AdminController _controller;

        public AdminPanel(User user)
        {
            // Ensure we have an Admin object
            _admin = new Admin(user.Id, user.Username, user.Email);
            _controller = new AdminController(_admin);
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ADMIN PANEL === Admin: {_admin.Username}");
                Console.WriteLine("1. Add Organizer");
                Console.WriteLine("2. Delete Organizer");
                Console.WriteLine("3. List Organizers");
                Console.WriteLine("4. Back to Home");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddOrganizer();
                        break;
                    case "2":
                        DeleteOrganizer();
                        break;
                    case "3":
                        ListOrganizers();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void AddOrganizer()
        {
            Console.Clear();
            Console.WriteLine("=== ADD NEW ORGANIZER ===");
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            bool success = _controller.AddOrganizer(username, email, password);
            Console.WriteLine(success ? "Organizer added successfully!" : "Failed to add organizer.");
            Console.ReadKey();
        }

        private void DeleteOrganizer()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE ORGANIZER ===");
            Console.Write("Enter Organizer ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int organizerId))
            {
                Console.WriteLine("Invalid ID.");
                Console.ReadKey();
                return;
            }

            bool success = _controller.DeleteOrganizer(organizerId);
            Console.WriteLine(success ? "Organizer deleted successfully!" : "Failed to delete organizer.");
            Console.ReadKey();
        }

        private void ListOrganizers()
        {
            Console.Clear();
            Console.WriteLine("=== LIST OF ORGANIZERS ===");
            _controller.ListOrganizers();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
