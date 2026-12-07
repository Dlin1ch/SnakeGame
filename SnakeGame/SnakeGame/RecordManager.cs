using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.IO;

namespace SnakeGame
{
    public class RecordManager
    {
        private string filePath = "records.json";

        public Dictionary<string, int> Records { get; private set; }

        public RecordManager()
        {
            Records = new Dictionary<string, int>();
            Load();
        }

        public void Load()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Records = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
            }
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(Records, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void UpdateRecord(string mode, int score)
        {
            if (!Records.ContainsKey(mode) || score > Records[mode])
            {
                Records[mode] = score;
                Save();
            }
        }

        public int GetRecord(string mode)
        {
            return Records.ContainsKey(mode) ? Records[mode] : 0;
        }
    }
}
