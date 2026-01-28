using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using UniversityEventManagement.Models;
using UniversityEventManagement.Data;

namespace UniversityEventManagement.Controllers
{
    public class StudentController
    {
        private readonly Student _student;

        public StudentController(Student student)
        {
            _student = student;
        }

        // Get all events
        public List<Event> GetAllEvents()
        {
            var events = new List<Event>();
            string query = "SELECT * FROM events";

            try
            {
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        events.Add(new Event
                        {
                            Id = reader.GetInt32("id"),
                            Title = reader.GetString("title"),
                            EventDate = reader.GetDateTime("event_date"),
                            Venue = reader.GetString("venue"),
                            Category = reader.GetString("category"),
                            Description = reader.GetString("description"),
                            MaxSeats = reader.GetInt32("max_seats"),
                            OrganizerId = reader.GetInt32("organizer_id")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching events: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }

            return events;
        }

        // Register for event
        public bool RegisterForEvent(int eventId)
        {
            try
            {
                // Check if already registered
                string checkQuery = "SELECT COUNT(*) FROM registrations WHERE user_id=@uid AND event_id=@eid";
                using (var cmd = new MySqlCommand(checkQuery, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@uid", _student.Id);
                    cmd.Parameters.AddWithValue("@eid", eventId);
                    int exists = Convert.ToInt32(cmd.ExecuteScalar());
                    if (exists > 0) return false;
                }

                // Check seat availability
                int maxSeats = 0, registeredSeats = 0;
                string seatQuery = "SELECT max_seats FROM events WHERE id=@id";
                string regCountQuery = "SELECT COUNT(*) FROM registrations WHERE event_id=@id";

                using (var cmd = new MySqlCommand(seatQuery, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@id", eventId);
                    maxSeats = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (var cmd = new MySqlCommand(regCountQuery, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@id", eventId);
                    registeredSeats = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (registeredSeats >= maxSeats) return false;

                // Register
                string insertQuery = "INSERT INTO registrations (user_id, event_id) VALUES (@uid,@eid)";
                using (var cmd = new MySqlCommand(insertQuery, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@uid", _student.Id);
                    cmd.Parameters.AddWithValue("@eid", eventId);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        // Get registered events
        public List<Event> GetRegisteredEvents()
        {
            var events = new List<Event>();
            string query = @"SELECT e.id, e.title, e.event_date, e.venue
                             FROM events e
                             INNER JOIN registrations r ON e.id = r.event_id
                             WHERE r.user_id=@uid";

            try
            {
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@uid", _student.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new Event
                            {
                                Id = reader.GetInt32("id"),
                                Title = reader.GetString("title"),
                                EventDate = reader.GetDateTime("event_date"),
                                Venue = reader.GetString("venue")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching registered events: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }

            return events;
        }

        // Get notifications
        public List<string> GetNotifications()
        {
            var notifications = new List<string>();
            string query = "SELECT message, type, sent_at FROM notifications WHERE user_id=@uid ORDER BY sent_at DESC";

            try
            {
                using (var cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@uid", _student.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            notifications.Add($"[{reader.GetString("type")}] {reader.GetString("message")} ({reader.GetDateTime("sent_at")})");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching notifications: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }

            return notifications;
        }
    }
}
