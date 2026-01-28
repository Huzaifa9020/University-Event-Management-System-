using System;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Patterns.Factory
{
    public static class UserFactory
    {
        public static User CreateUser(int id, string username, string email, string role)
        {
            return role switch
            {
                "Student" => new Student(id, username, email),
                "Organizer" => new Organizer(id, username, email),
                "Admin" => new Admin(id, username, email),
                _ => throw new ArgumentException("Invalid user role")
            };
        }
    }
}
