using System;
using UniversityEventManagement.Models;
using UniversityEventManagement.Controllers;
using UniversityEventManagement.Patterns.Strategy;
using UniversityEventManagement.Patterns.Observer;
using System.Collections.Generic;

namespace UniversityEventManagement.Views
{
    public class OrganizerDashboard
    {
        private readonly User _organizer;
        private readonly EventController _eventController;

        // Pass EventSubject here
        public OrganizerDashboard(User organizer, EventSubject subject)
        {
            _organizer = organizer;
            _eventController = new EventController(subject);
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Welcome Organizer: {_organizer.Username}");
                Console.WriteLine("1. Create Event");
                Console.WriteLine("2. View My Events");
                Console.WriteLine("3. Update Event");
                Console.WriteLine("4. Delete Event");
                Console.WriteLine("5. Change Notification Type (Email/SMS)");
                Console.WriteLine("6. Send Notification");
                Console.WriteLine("7. Back to Home");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateEvent();
                        break;
                    case "2":
                        ViewEvents();
                        break;
                    case "3":
                        UpdateEvent();
                        break;
                    case "4":
                        DeleteEvent();
                        break;
                    case "5":
                        ChangeNotificationType();
                        break;
                    case "6":
                        SendNotification();
                        break;
                    case "7":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void CreateEvent()
        {
            Console.Clear();
            Console.Write("Title: ");
            string title = Console.ReadLine();
            Console.Write("Date (yyyy-MM-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.Write("Venue: ");
            string venue = Console.ReadLine();
            Console.Write("Category: ");
            string category = Console.ReadLine();
            Console.Write("Description: ");
            string desc = Console.ReadLine();
            Console.Write("Max Seats: ");
            int seats = int.Parse(Console.ReadLine());

            var evnt = new Event(title, date, venue, category, desc, seats, _organizer.Id);
            _eventController.CreateEvent(evnt);
            Console.ReadKey();
        }

        private void ViewEvents()
        {
            Console.Clear();
            var events = _eventController.GetOrganizerEvents(_organizer.Id);
            if (events.Count == 0)
                Console.WriteLine("No events found.");
            foreach (var ev in events)
                ev.Display();

            Console.ReadKey();
        }

        private void UpdateEvent()
        {
            Console.Clear();
            Console.Write("Enter event title to update: ");
            string title = Console.ReadLine();

            Console.Write("New Date (yyyy-MM-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.Write("New Venue: ");
            string venue = Console.ReadLine();
            Console.Write("New Category: ");
            string category = Console.ReadLine();
            Console.Write("New Description: ");
            string desc = Console.ReadLine();
            Console.Write("New Max Seats: ");
            int seats = int.Parse(Console.ReadLine());

            var evnt = new Event(title, date, venue, category, desc, seats, _organizer.Id);
            _eventController.UpdateEvent(evnt);
            Console.ReadKey();
        }

        private void DeleteEvent()
        {
            Console.Clear();
            Console.Write("Enter event title to delete: ");
            string title = Console.ReadLine();
            _eventController.DeleteEvent(title, _organizer.Id);
            Console.ReadKey();
        }

        private void ChangeNotificationType()
        {
            Console.Clear();
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    _eventController.SetNotificationStrategy(new EmailStrategy());
                    Console.WriteLine("Notification strategy set to Email.");
                    break;
                case "2":
                    _eventController.SetNotificationStrategy(new SMSStrategy());
                    Console.WriteLine("Notification strategy set to SMS.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
            Console.ReadKey();
        }

        private void SendNotification()
        {
            Console.Clear();
            Console.Write("Enter Event ID to send notification: ");
            int eventId = int.Parse(Console.ReadLine());
            Console.Write("Enter User ID to send notification to: ");
            int userId = int.Parse(Console.ReadLine());
            Console.Write("Enter message: ");
            string message = Console.ReadLine();

            _eventController.SendNotification(userId, eventId, message);
            Console.ReadKey();
        }
    }
}
