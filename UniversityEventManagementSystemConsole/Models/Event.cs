using System;

namespace UniversityEventManagement.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime EventDate { get; set; }
        public string Venue { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public int MaxSeats { get; set; }
        public int OrganizerId { get; set; }

        public Event() { }

        public Event(string title, DateTime eventDate, string venue, string category, string description, int maxSeats, int organizerId)
        {
            Title = title;
            EventDate = eventDate;
            Venue = venue;
            Category = category;
            Description = description;
            MaxSeats = maxSeats;
            OrganizerId = organizerId;
        }

        public void Display()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Date: {EventDate.ToShortDateString()}");
            Console.WriteLine($"Venue: {Venue}");
            Console.WriteLine($"Category: {Category}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Max Seats: {MaxSeats}");
            Console.WriteLine("----------------------------------");
        }
    }
}
