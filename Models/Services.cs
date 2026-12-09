using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HabitTracker.Models
{
    public static class Services
    {
        public static string? CurrentUser { get; set; }
        public static List<Habit> Habits { get; set; } = new();
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static void Loadhabits(string? username = null)
        {
            var jsonLines = Load(GetFilePath(CurrentUser)) ?? new List<string>();
            Habits = ConvertJsonToHabit(string.Join(Environment.NewLine, jsonLines)) ?? new List<Habit>();
        }

        public static void Savehabits()
        {
            if (CurrentUser == null) return;
            Save(GetFilePath(CurrentUser), new List<string> { ConvertHabitToJson(Habits)});
        }

        public static string ConvertHabitToJson(List<Habit> h)
        {
            return JsonSerializer.Serialize(h, Options);
        }

        public static List<Habit>? ConvertJsonToHabit(string json)
        {
            try { return JsonSerializer.Deserialize<List<Habit>>(json, Options); }
            catch (JsonException e) { return null; }
        }

        public static string GetFilePath(string currentUser)
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(root, "MakeOrBreakIt");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, $"habits_{currentUser}.txt");
        }

        public static void Save(string path, List<string> items)
        {
            File.WriteAllLines(path, items);
        }

        public static List<string> Load(string path)
        {
            return File.Exists(path)
                ? new List<string>(File.ReadAllLines(path)) 
                : new List<string>();
            //if (File.Exists(path)) return new List<string>(File.ReadAllLines(path));
            //else return new List<string>();
        }

    }
}
