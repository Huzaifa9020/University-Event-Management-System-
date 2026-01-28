using System;
using MySql.Data.MySqlClient;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;
using UniversityEventManagement.Patterns.Factory;

namespace UniversityEventManagement.Controllers
{
    public class AuthController
    {
        public void Register(string username, string email, string password, string role)
        {
            if (role == "Admin")
            {
                Console.WriteLine("Admin registration is not allowed.");
                return;
            }

            string query = @"INSERT INTO users (username, email, password, role)
                             VALUES (@username, @email, @password, @role)";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password); // plain for now
                    cmd.Parameters.AddWithValue("@role", role);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("User Registered Successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Registration failed: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        public User Login(string username, string password)
        {
            string query = @"SELECT id, username, email, role
                             FROM users
                             WHERE username=@username AND password=@password";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return UserFactory.CreateUser(
                                reader.GetInt32("id"),
                                reader.GetString("username"),
                                reader.GetString("email"),
                                reader.GetString("role")
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Login error: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }

            Console.WriteLine("Invalid username or password.");
            return null;
        }
    }
}
