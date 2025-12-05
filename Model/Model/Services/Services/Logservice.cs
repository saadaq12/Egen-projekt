using System;
using System.IO;
using System.Text.Json;

namespace BudgetManager.Services
{
    public static class LogService
    {
        private static readonly string LogFile = "log.json";

        public static void Log(string level, string message)
        {
            try
            {
                var entry = new { Time = DateTime.UtcNow, Level = level, Message = message };
                string existing = File.Exists(LogFile) ? File.ReadAllText(LogFile) : "[]";
                var list = JsonSerializer.Deserialize<System.Collections.Generic.List<object>>(existing) ?? new();
                list.Add(entry);
                File.WriteAllText(LogFile, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Don't crash app on logging error
            }
        }
    }
}
