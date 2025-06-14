using Models;

namespace TrainWise.Models
{
    public class User
    {
        public long Id { get; set; }

        public string Username { get; private set; }

        public string Email { get; private set; }

        public string PasswordHash { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public List<Schedule> Schedules { get; set; }

        public User()
        {
        }

        public User(string username, string email, string passwordHash, DateTime? createdAt = null)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            CreatedAt = createdAt ?? DateTime.UtcNow;
        }
    }
}