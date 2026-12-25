using System;

namespace InventoryOOP2
{
    /// <summary>
    /// Represents an authenticated application user stored in the Users table.
    /// </summary>
    public class User
    {
        private string username;
        private string fullName;

        public int Id { get; set; }

        public string Username
        {
            get => username;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Username must be at least 3 characters.");
                username = value.Trim();
            }
        }

        public string FullName
        {
            get => fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                fullName = value.Trim();
            }
        }

        public string PasswordHash { get; set; }
        public string Role { get; set; } = "Staff";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
