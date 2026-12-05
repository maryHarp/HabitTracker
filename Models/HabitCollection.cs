using ABI.Windows.ApplicationModel.Activation;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Media.Protection.PlayReady;
using WinRT.HabitTrackerVtableClasses;

namespace HabitTracker.Models
{
    public class HabitCollection
    {
        private List<Habit> _habits;
        public HabitCollection() { _habits = null; }

        public static void LoadList()
        {
            //_habits = new List<Habit> { 
            //    new Habit("Stop Smoking", "Stop smoking for 3 days of the week", 3),
            //    new Habit("Workout", "Go to the gym for 2 days of the week for an hour minimum", 2),
            //    new Habit("Sleep for 8 hours", "Do at least 5 days of the week", 5)
            //};

            //throw new NotImplementedException();
            // TODO: Connect to MongoDB
            // If list is null, make empty
            // TODO: Grab user and pull correct habit collection
            // If list is empty, maybe prompt user that there are none and to create one as a suggestion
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

        public static void AddHabit(Habit habit)
        {
            // TODO: Paxton's Functionality
        }

        public static async Task<bool> DeleteHabit(Habit habit, int index)
        {
            //if (habit == null || index == 0 || index >= _habits.Count)
                return false;


            //handle with ui to comfirm
            bool userConfirmed = true;

            if (userConfirmed)
            {
                //_habits.RemoveAt(index);

                //update save

                return true;
            }
            return false;
        }
    }

}
