using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HabitTracker.Models
{
    public class Services
    {
        private const string FileName = "user_data.json";
        private const string FolderName = "MakeItOrBreakIt";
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
            return Path.Combine(folder, FileName);
        }


    }
}
