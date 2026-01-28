namespace UniversityEventManagement.Models
{
    public abstract class User
    {
        public int Id { get; protected set; }
        public string Username { get; protected set; }
        public string Email { get; protected set; }
        public string Role { get; protected set; }

        protected User(int id, string username, string email, string role)
        {
            Id = id;
            Username = username;
            Email = email;
            Role = role;
        }

        public abstract void DisplayDashboard();
    }
}
