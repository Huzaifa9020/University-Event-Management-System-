using System;
using MySql.Data.MySqlClient;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Controllers
{
    public class AdminController
    {
        private readonly Admin _admin;

        public AdminController(Admin admin)
        {
            _admin = admin;
        }

        // Add a new organizer
        public bool AddOrganizer(string username, string email, string password)
        {
            try
            {
                string query = "INSERT INTO users (username, email, password, role) VALUES (@username,@email,@password,'Organizer')";
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding organizer: " + ex.Message);
                return false;
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        // Delete an existing organizer by ID
        public bool DeleteOrganizer(int organizerId)
        {
            try
            {
                string query = "DELETE FROM users WHERE id=@id AND role='Organizer'";
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@id", organizerId);
                    int affected = cmd.ExecuteNonQuery();
                    return affected > 0; // true if deleted
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting organizer: " + ex.Message);
                return false;
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        // Optional: List all organizers
        public void ListOrganizers()
        {
            string query = "SELECT id, username, email FROM users WHERE role='Organizer'";
            try
            {
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("=== Organizers List ===");
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader.GetInt32("id")}, Username: {reader.GetString("username")}, Email: {reader.GetString("email")}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching organizers: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }
    }
}
