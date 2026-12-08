using ABI.Windows.ApplicationModel.Activation;
using System;
using System.Collections.Generic;
using System.Text;

namespace HabitTracker.Models
{
    public class UserCollection
    {
        private List<User> _userList = new List<User>();

        public UserCollection()
        {
            _userList = LoadList();
        }

        public List<User> UserList { get; set; }

        private static List<User> LoadList()
        {
            throw new NotImplementedException();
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

        public bool LoginValidation(User attemptedLogin)
        {
            //loops through created and saved logins to match user and pass to the attempted login
            //returns true if found
            foreach(User savedUser in _userList)
            {
                if(savedUser.Username == attemptedLogin.Username &&
                    savedUser.Password == attemptedLogin.Password)
                {
                    return true;
                }
            }
            return false;

        }


        
    }

}
