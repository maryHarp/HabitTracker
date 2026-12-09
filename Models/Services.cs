using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace HabitTracker.Models
{
    public static class Services
    {
        public static string? CurrentUser { get; set; }
        public static List<Habit> Habits { get; set; } = new();
        public static List<User> Users { get; set; } = new();
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static void Loadhabits(string? username = null)
        {
            var jsonLines = Load(GetFilePath(CurrentUser, true)) ?? new List<string>();
            Habits = ConvertJsonToHabit(string.Join(Environment.NewLine, jsonLines)) ?? new List<Habit>();
        }
        public static void LoadUsers()
        {
            var jsonLines = Load(GetFilePath(null, false)) ?? new List<string>();
            Users = ConvertJsonToUser(string.Join(Environment.NewLine, jsonLines)) ?? new List<User>();
        }

        public static void Savehabits()
        {
            if (CurrentUser == null) return;
            Save(GetFilePath(CurrentUser, true), new List<string> { ConvertHabitToJson(Habits) });
        }

        public static void SaveUsers()
        {
            if (CurrentUser == null) return;
            Save(GetFilePath(CurrentUser, true), new List<string> { ConvertUserToJson(Users) });
        }

        public static string ConvertHabitToJson(List<Habit> h)
        {
            return JsonSerializer.Serialize(h, Options);
        }

        public static string ConvertUserToJson(List<User> u)
        {
            return JsonSerializer.Serialize(u, Options);
        }

        public static List<Habit>? ConvertJsonToHabit(string json)
        {
            try { return JsonSerializer.Deserialize<List<Habit>>(json, Options); }
            catch (JsonException e) { return null; }
        }

        public static List<User>? ConvertJsonToUser(string json)
        {
            try { return JsonSerializer.Deserialize<List<User>>(json, Options); }
            catch (JsonException e) { return null; }
        }

        public static string GetFilePath(string? currentUser, bool isHabit)
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(root, "MakeOrBreakIt");
            Directory.CreateDirectory(folder);
            if (isHabit) return Path.Combine(folder, $"habits_{currentUser}.txt");
            else return Path.Combine(folder, $"users.txt");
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
