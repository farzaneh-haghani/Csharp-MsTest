using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace UserServiceTest
{
    public class UserService
    {
        public Dictionary<String, User> users = new Dictionary<String, User>();

        public void RegisterUser(String username, String password, String role)
        {
            if (username == null || username.Trim().Length == 0)
            {
                throw new ArgumentException();
            }
            if (password.Length < 8 || !Regex.IsMatch(password, @"\d") || !Regex.IsMatch(password, @"[!@#$%^&*()]"))
            {
                throw new ArgumentException();
            }
            if (role != "manager" && role != "admin" && role != "support" && role != "trainer")
            {
                throw new ArgumentException();
            }
            users.Add(username, new User(username, password, role));
        }

        public bool LoginUser(string username, string password)
        {
            if (username == null || username.Trim().Length == 0)
            {
                throw new ArgumentException();
            }

            if (!users.ContainsKey(username))
            {
                throw new ArgumentException();
            }

            User user = users[username];
            if (username == user.Username && password == user.Password)
            {
                return true;
            }

            return false;
        }

        public bool HasAccess(string username, string requiredRole)
        {
            if (username == null || username.Trim().Length == 0)
            {
                throw new ArgumentException();
            }

            User user = users[username];

            if (user.Role == requiredRole)
            {
                return true;
            }
            return false;
        }
    }
}
