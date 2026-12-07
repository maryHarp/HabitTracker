using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace HabitTracker.Models
{
    public class User
    {
        private static int Count = 0;
        private string _email;
        private string _username;
        private string _password;
        private HabitCollection _habits;


        public User(string email, string user, string password, HabitCollection habits)
        {
            _email = email;
            _username = user;
            _password = password;
            _habits = new HabitCollection();
        }

        public int Id { get; set; } = Count++;

        public string Email
        {
            get { return _email; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be null or blank.");
                _email = value;
            }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be null or blank.");
                _username = value;
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Password cannot be null or blank.");
                _password = value;
            }
        }

        public HabitCollection Habits
        {
            get { return _habits; }
            set
            {
                _habits = value;
            }
        }

        
    }
}