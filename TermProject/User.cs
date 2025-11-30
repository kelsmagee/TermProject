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
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public User() { }

        public User(int id, string full, string email, string pass)
        {
            UserId = id;
            FullName = full;
            Email = email;
            Password = pass;
        }
    }
}
