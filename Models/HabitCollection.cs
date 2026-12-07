using ABI.Windows.ApplicationModel.Activation;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Windows.Media.Protection.PlayReady;
using WinRT.HabitTrackerVtableClasses;

namespace HabitTracker.Models
{
    public class HabitCollection
    {
<<<<<<< HEAD
        private List<Habit> _habits;
        public HabitCollection() { _habits = new List<Habit>; }
=======
        public ObservableCollection<Habit> _habits { get; } = new();
>>>>>>> 7306aedae2118ca7a1fc4ef21839410b66acb469

        private static void LoadList()
        {
            throw new NotImplementedException();
        }

        private static void SaveList()
        {
            throw new NotImplementedException();
            // TODO: Before user exits program, the list must be saved so no data is lost
            // When people make changes, they should confirm to save changes
        }

        private static void RetreiveList()
        {
            throw new NotImplementedException();
            // TODO: Separate method to call back data so we're not consistently making calls to the database (don't brick the database type shit)
            // TODO: When editing the list, all calls will go through the collection first before we
            //          save to database entirely. 
        }

        public void AddHabit(Habit habit)
        {
            _habits.Add(habit);
        }

        public void DeleteHabit(Habit habitToDelete)
        {
            var habitToRemove = _habits.FirstOrDefault(h => h.Name == habitToDelete.Name);

            if (habitToRemove != null)
            {
                //update json file
                _habits.Remove(habitToRemove);

            }
        }
    }

}
