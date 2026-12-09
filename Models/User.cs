using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace HabitTracker.Models
{
    public class User
    {
        private static int Count = 0;
        private string _email;
        private string _username;
        private string _password;

        public User(string email, string user, string password, ObservableCollection<Habit>? habits = null)
        {
            _email = email;
            _username = user;
            _password = password;
            Habits = habits ?? new ObservableCollection<Habit>();
        }

        [JsonPropertyName("Id")]
        public int Id { get; set; } = Count++;

        [JsonPropertyName("Email")]
        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be null or blank.");
                _email = value;
            }
        }

        [JsonPropertyName("Username")]
        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be null or blank.");
                _username = value;
            }
        }

        [JsonPropertyName("Password")]
        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Password cannot be null or blank.");
                _password = value;
            }
        }

        [JsonIgnore]
        public ObservableCollection<Habit> Habits { get; set; }

        public void Addhabit(Habit? habit) => Habits.Add(habit);

        public void DeleteHabit(Habit? habit) => Habits.Remove(habit);

    }
}