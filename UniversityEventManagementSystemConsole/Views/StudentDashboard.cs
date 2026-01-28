using System;
using System.Collections.Generic;
using UniversityEventManagement.Controllers;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Views
{
    public class StudentDashboard
    {
        private readonly Student _student;
        private readonly StudentController _controller;

        public StudentDashboard(Student student)
        {
            _student = student;
            _controller = new StudentController(student);
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Welcome Student: {_student.Username}");
                Console.WriteLine("1. View All Events");
                Console.WriteLine("2. Register for Event");
                Console.WriteLine("3. My Registered Events");
                Console.WriteLine("4. View Notifications");
                Console.WriteLine("5. Back to Home");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewAllEvents();
                        break;
                    case "2":
                        RegisterForEvent();
                        break;
                    case "3":
                        ViewRegisteredEvents();
                        break;
                    case "4":
                        ViewNotifications();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ViewAllEvents()
        {
            Console.Clear();
            Console.WriteLine("=== All Events ===");
            List<Event> events = _controller.GetAllEvents();

            foreach (var ev in events)
            {
                Console.WriteLine($"ID: {ev.Id}, Title: {ev.Title}, Date: {ev.EventDate.ToShortDateString()}, Venue: {ev.Venue}, Seats: {ev.MaxSeats}");
            }

            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private void RegisterForEvent()
        {
            Console.Clear();
            Console.Write("Enter Event ID to register: ");
            if (!int.TryParse(Console.ReadLine(), out int eventId))
            {
                Console.WriteLine("Invalid ID.");
                Console.ReadKey();
                return;
            }

            bool success = _controller.RegisterForEvent(eventId);
            Console.WriteLine(success ? "Registered successfully!" : "Failed to register (seat full or already registered).");
            Console.ReadKey();
        }

        private void ViewRegisteredEvents()
        {
            Console.Clear();
            Console.WriteLine("=== My Registered Events ===");
            List<Event> events = _controller.GetRegisteredEvents();

            foreach (var ev in events)
            {
                Console.WriteLine($"ID: {ev.Id}, Title: {ev.Title}, Date: {ev.EventDate.ToShortDateString()}, Venue: {ev.Venue}");
            }

            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private void ViewNotifications()
        {
            Console.Clear();
            Console.WriteLine("=== My Notifications ===");
            List<string> notifications = _controller.GetNotifications();

            foreach (var note in notifications)
            {
                Console.WriteLine(note);
            }

            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}
