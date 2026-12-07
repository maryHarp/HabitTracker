using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HabitTracker.Models
{
    public class Services
    {
        private const string UserFileName = "user_data.txt";
        private const string HabitFileName = "habit_data.txt";
        private const string FolderName = "MakeOrBreakIt";
        private static readonly List<string> Users = new();
        private static readonly List<string> Habits = new();

        public Services()
        {
            Save(GetFilePath(), Users);
        }

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static string ConvertUserToJson(User u)
        {
            return JsonSerializer.Serialize(u, Options);
        }

        public static User? ConvertJsonToUser(string json)
        {
            try { return JsonSerializer.Deserialize<User>(json, Options); }
            catch (JsonException e) { return null; }
        }

        public static string GetFilePath()
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(root, FolderName);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, UserFileName);
        }

        public static void Save(string path, List<string> items)
        {
            File.WriteAllLines(path, items);
        }

        public static List<string> Load(string path)
        {
            if (File.Exists(path)) return new List<string>(File.ReadAllLines(path));
            else return new List<string>();
        }

    }
}
