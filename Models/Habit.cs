using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace HabitTracker.Models
{
    public class Habit
    {
        private const int MinFrequency = 1;
        private const int MaxFrequency = 7;
        private const float MinProgress = 0.0f;
        private const float MaxProgress = 100.0f;
        private const int DeactivateChecker = 7;
        private const float ProgressChecker = 80.0f;
        private readonly List<DateTime> _completionDates;

        private bool _completedToday;
        private int _streak;

        public Habit(string name, string description, int frequency, bool completedToday)
        {
            Name = name;
            Description = description;
            Frequency = frequency;
            Progress = 0.0f;
            CreationDate = DateTime.UtcNow;
            Streak = 0;
            _completionDates = new List<DateTime>();
            CompletedToday = completedToday;
        }

        #region Getters/Setters
        [JsonPropertyName("Name")]
        public string Name
        {
            get;
            set
            {
                if (IsValidHabitName(value)) field = value;
            }
        }

        [JsonPropertyName("CompletedToday")]
        public bool CompletedToday
        {
            get { return _completedToday; }
            set { _completedToday = value; }
        }

        [JsonPropertyName("Description")]
        public string Description
        {
            get;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Description cannot be null or blank.");
                field = value;
            }
        }

        [JsonPropertyName("Frequency")]
        public int Frequency
        {
            get;
            set
            {
                if (value < MinFrequency || value > MaxFrequency) throw new ArgumentException("Frequency must be between 1 and 7 (inclusive).");
                field = value;
            }
        }

        /**
         * Sets _isActive false if habit date is less than or equal to DeactivateChecker.
         * If date is greater than DeactivateChekcer, set _isActive false is _progressRate is greater than ProgressChecker.
         * Sets _isActive true if either conditions are met.
         */
        [JsonPropertyName("IsActive")]
        public bool IsActive
        {
            get;
            set
            {
                if (ActiveDaysTotal() <= DeactivateChecker) field = false;
                else if (Progress >= ProgressChecker) field = false;
                else field = true;
            }
        }

        [JsonPropertyName("Progress")]
        public float Progress
        {
            get;
            set
            {
                if (value < MinProgress || value > MaxProgress) throw new ArgumentException("Progress must be between 0 and 100 (inclusive).");
                field = value;
            }
        }

        [JsonPropertyName("CreationDate")]
        public DateTime CreationDate { get; set; }

        [JsonPropertyName("Streak")]
        public int Streak
        {
            get { return _streak; }
            set
            {
                if (value < 0) throw new ArgumentException("Streak cannot go below 0.");
                _streak = value;
                LastChangedDate = DateTime.Today;
            }
        }

        public DateTime LastChangedDate { get; set; }

        #endregion

        #region Functions
        public static bool IsValidHabitName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name cannot be null or blank.");
            string pattern = @"^[a-zA-z0-9\s]+$";
            if (!Regex.IsMatch(newName, pattern)) throw new ArgumentException("Name can only contain letters and numbers.");

            return true;
        }

        [JsonIgnore]
        public IReadOnlyList<DateTime> CompletionDates => _completionDates.AsReadOnly();
        
        public void RecordCompletion(DateTime? completionDate = null)
        {
            DateTime targetDate = (completionDate ?? DateTime.UtcNow).Date;

            if (!_completionDates.Contains(targetDate))
            {
                _completionDates.Add(targetDate);
            }
        }

        public bool MissedADay()
        {
            if (LastChangedDate != DateTime.Today.AddDays(-1) && LastChangedDate != DateTime.Today) return true;
            else return false;
        }
        
        public bool IsCompletedToday()
        {
            return _completionDates.Contains(DateTime.UtcNow.Date);
        }
        public bool IsCompletedYesterday()
        {
            DateTime yesterday = DateTime.UtcNow.Date.AddDays(-1);
            return _completionDates.Contains(yesterday);
        }

        private int ActiveDaysTotal()
        {
            DateTime now = DateTime.UtcNow;
            return (now.Date - CreationDate.Date).Days + 1;
        }

        public int GetCurrentStreak()
        {
            if(CompletionDates.Count == 0) return 0;
            DateTime today = DateTime.UtcNow.Date;

            DateTime checkDate = today;

            if (!IsCompletedYesterday() && !IsCompletedToday())
            {
                return 0;
            }

            if (IsCompletedToday())
            {
                checkDate = today;
            } else
            {
                checkDate = today.AddDays(-1);
            }

            int streak = 0;
            while (_completionDates.Contains(checkDate))
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }
            return streak;
        }

        #endregion
    }
}
