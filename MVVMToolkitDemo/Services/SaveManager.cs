using MVVMToolkitDemo.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace MVVMToolkitDemo.Services
{
    internal class SaveManager
    {
        private readonly string _filePath = Path.Combine(
             Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "battle.json");

        public void Save<T>(IEnumerable<T> items)
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(items,
                new JsonSerializerOptions { WriteIndented = true }));
        }

        public IEnumerable<T>? Load<T>()
        {
            if (!File.Exists(_filePath))
                return null;

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_filePath));
        }
    }
}
