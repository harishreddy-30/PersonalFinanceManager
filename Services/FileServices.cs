using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Services
{
    public class FileService
    {
        private const string FilePath = "data.json";

        public void Save(List<User> users)
        {
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(FilePath, json);
        }

        public List<User> Load()
        {
            if (!File.Exists(FilePath))
                return new List<User>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
    }
}
