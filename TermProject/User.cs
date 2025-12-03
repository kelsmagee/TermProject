using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; }
        public User() 
        {

        }

        public User(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
            CreatedAt = CreatedAt;
        }
        public User(int userId, string name, string email, string password, DateTime createdAt)
        {
            UserId = userId;
            Name = name;
            Email = email;
            Password = password;
            CreatedAt = DateTime.Now;
        }
        public override string ToString()
        {
            return $"{Name} ({Email})";
        }

    }
}
