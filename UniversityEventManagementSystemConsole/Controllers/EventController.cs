using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;
using UniversityEventManagement.Patterns.Strategy;
using UniversityEventManagement.Patterns.Observer;

namespace UniversityEventManagement.Controllers
{
    public class EventController
    {
        private INotificationStrategy _notificationStrategy = new EmailStrategy(); // default
        private readonly EventSubject _eventSubject;

        public EventController(EventSubject subject)
        {
            _eventSubject = subject;
        }

        public void SetNotificationStrategy(INotificationStrategy strategy)
        {
            _notificationStrategy = strategy;
        }

        public void CreateEvent(Event evnt)
        {
            string query = @"INSERT INTO events 
                             (title, event_date, venue, category, description, max_seats, organizer_id)
                             VALUES (@title, @event_date, @venue, @category, @description, @max_seats, @organizer_id)";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@title", evnt.Title);
                    cmd.Parameters.AddWithValue("@event_date", evnt.EventDate);
                    cmd.Parameters.AddWithValue("@venue", evnt.Venue);
                    cmd.Parameters.AddWithValue("@category", evnt.Category);
                    cmd.Parameters.AddWithValue("@description", evnt.Description);
                    cmd.Parameters.AddWithValue("@max_seats", evnt.MaxSeats);
                    cmd.Parameters.AddWithValue("@organizer_id", evnt.OrganizerId);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Event created successfully.");
                }

                // Notify all attached students
                _eventSubject.Notify(evnt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating event: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        public List<Event> GetOrganizerEvents(int organizerId)
        {
            var list = new List<Event>();
            string query = @"SELECT * FROM events WHERE organizer_id=@organizer_id";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@organizer_id", organizerId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Event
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
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching events: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
            return list;
        }

        public void UpdateEvent(Event evnt)
        {
            string query = @"UPDATE events 
                             SET event_date=@event_date, venue=@venue, category=@category, description=@description, max_seats=@max_seats
                             WHERE title=@title AND organizer_id=@organizer_id";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@event_date", evnt.EventDate);
                    cmd.Parameters.AddWithValue("@venue", evnt.Venue);
                    cmd.Parameters.AddWithValue("@category", evnt.Category);
                    cmd.Parameters.AddWithValue("@description", evnt.Description);
                    cmd.Parameters.AddWithValue("@max_seats", evnt.MaxSeats);
                    cmd.Parameters.AddWithValue("@title", evnt.Title);
                    cmd.Parameters.AddWithValue("@organizer_id", evnt.OrganizerId);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        Console.WriteLine("Event updated successfully.");
                    else
                        Console.WriteLine("Event not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating event: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        public void DeleteEvent(string title, int organizerId)
        {
            string query = @"DELETE FROM events WHERE title=@title AND organizer_id=@organizer_id";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@organizer_id", organizerId);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        Console.WriteLine("Event deleted successfully.");
                    else
                        Console.WriteLine("Event not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting event: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }

        public void SendNotification(int userId, int eventId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                EventId = eventId,
                Message = message,
                Type = _notificationStrategy.GetType().Name.Replace("Strategy", ""),
                SentAt = DateTime.Now
            };

            _notificationStrategy.SendNotification(notification);

            // Save to DB
            string query = @"INSERT INTO notifications (user_id, event_id, message, type) 
                             VALUES (@user_id, @event_id, @message, @type)";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseConnection.Instance.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@user_id", notification.UserId);
                    cmd.Parameters.AddWithValue("@event_id", notification.EventId);
                    cmd.Parameters.AddWithValue("@message", notification.Message);
                    cmd.Parameters.AddWithValue("@type", notification.Type);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving notification: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.Instance.CloseConnection();
            }
        }
    }
}
