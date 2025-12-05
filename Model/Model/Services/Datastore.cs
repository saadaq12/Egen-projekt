using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Spectre.Console;

namespace Model 
{
    public class DataStore<T> where T : class
    {
        private readonly string _filePath;
        public List<T> Items { get; set; } = new List<T>();

        public DataStore(string filePath)
        {
            _filePath = filePath;
            LoadFromJson();
        }

        public void AddItem(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            Items.Add(item);
        }

        public bool RemoveItem(Predicate<T> predicate)
        {
            var it = Items.Find(predicate);
            if (it == null) return false;
            return Items.Remove(it);
        }

        public T? FindItem(Predicate<T> predicate) => Items.Find(predicate);

        public void SaveToJson()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(Items, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Fel vid sparning: {ex.Message}[/]");
                throw;
            }
        }

        public void LoadFromJson()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Items = new List<T>();
                    return;
                }

                var json = File.ReadAllText(_filePath);
                Items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Fel vid laddning av {_filePath}: {ex.Message}. En tom lista används.[/]");
                Items = new List<T>();
            }
        }
    }
}
