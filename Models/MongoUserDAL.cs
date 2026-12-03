using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace HabitTracker.Models
{
    public class MongoUserDAL
    {
        private readonly IMongoCollection<Habit> _habits;

        public MongoUserDAL()
        {
            string connectionString = "mongodb+srv://admin:<ilikebread>@habit-tracker.jgktuwh.mongodb.net/";
            var settings = MongoClientSettings.FromConnectionString(connectionString);
            var client = new MongoClient(settings);

            _habits = client.GetDatabase("users").GetCollection<Habit>("data");
        }

        // READ (all)
        public async Task<List<Habit>> GetAllAsync() => await _habits.Find(p => true).ToListAsync();

        // READ (one)
        public async Task<Habit?> GetByIdAsync(string id) => await _habits.Find(p => p.Id == id).FirstOrDefaultAsync();

        // CREATE
        public async Task<Habit> CreateAsync(Habit habit)
        {
            habit.Id = null;                       // let MongoDB generate the _id
            await _habits.InsertOneAsync(habit);
            return habit;                          // Id is filled in now
        }

        // UPDATE (replace the whole document)
        public async Task<Habit> UpdateAsync(string id, Habit habit)
        {
            habit.Id = id;
            await _habits.ReplaceOneAsync(p => p.Id == id, habit);
            return habit;
        }

        // DELETE
        public async Task DeleteAsync(string id) => await _habits.DeleteOneAsync(p => p.Id == id);
    }
}
