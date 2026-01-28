using System;
using UniversityEventManagement.Views;
using UniversityEventManagement.Models;
using UniversityEventManagement.Patterns.Observer;
using System.Collections.Generic;

namespace UniversityEventManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1️⃣ Create EventSubject (Observer pattern)
            EventSubject eventSubject = new EventSubject();

            // 2️⃣ Load all students from DB (for demo, create dummy)
            List<Student> students = new List<Student>
            {
                new Student(1, "Ali", "ali@mail.com"),
                new Student(2, "Sara", "sara@mail.com")
            };

            // Attach all students to the subject
            foreach (var student in students)
            {
                eventSubject.Attach(student);
            }

            // 3️⃣ Pass EventSubject to dashboards (OrganizerDashboard will use this)
            Console.WriteLine("==== UNIVERSITY EVENT MANAGEMENT SYSTEM ====");
            new HomeView().Show();
        }
    }
}
