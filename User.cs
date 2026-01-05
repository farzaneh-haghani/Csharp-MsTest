using System;
using System.Collections.Generic;
using System.Text;

namespace UserServiceTest
{
    public class User
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string Role { get; private set; }
        public User(String username, String password, String role)
        {
            this.Username = username;
            this.Password = password;
            this.Role = role;
        }
    }
}
