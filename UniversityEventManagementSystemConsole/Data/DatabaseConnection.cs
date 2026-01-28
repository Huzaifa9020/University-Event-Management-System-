using MySql.Data.MySqlClient;
using System;

namespace UniversityEventManagement.Data
{
    public sealed class DatabaseConnection
    {
        // Step 1: Private static instance
        private static DatabaseConnection _instance = null;

        // Step 2: MySQL connection object
        private MySqlConnection _connection;

        // Step 3: Connection string (adjust credentials)
        private readonly string _connectionString =
            "server=localhost;database=university_event_management;uid=root;pwd=root123;";

        // Step 4: Private constructor (prevents external instantiation)
        private DatabaseConnection()
        {
            _connection = new MySqlConnection(_connectionString);
        }

        // Step 5: Public instance access point
        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
                return _instance;
            }
        }

        // Step 6: Get open connection
        public MySqlConnection GetConnection()
        {
            if (_connection.State != System.Data.ConnectionState.Open)
            {
                _connection.Open();
            }
            return _connection;
        }

        // Step 7: Close connection safely
        public void CloseConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }
    }
}
