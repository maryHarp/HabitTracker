using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace HabitTracker.Models
{
    public class HabitCollection
    {
        public ObservableCollection<Habit> Habits { get; set; }

        public void Addhabit(Habit? habit) => Habits.Add(habit);

        public void DeleteHabit(Habit? habit) => Habits.Remove(habit);
    }
}
