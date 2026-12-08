using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HabitTracker.Models
{
    public class Services
    {
        private const string FileName = "habits.txt";
        private const string FolderName = "MakeOrBreakIt";
        private static readonly List<string> Habits = new();

        public Services()
        {
            Save(GetFilePath(), Habits);
        }

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static string ConvertUserToJson(Habit h)
        {
            return JsonSerializer.Serialize(h, Options);
        }

        public static Habit? ConvertJsonToUser(string json)
        {
            try { return JsonSerializer.Deserialize<Habit>(json, Options); }
            catch (JsonException e) { return null; }
        }

        public static string GetFilePath()
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(root, FolderName);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, FileName);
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
