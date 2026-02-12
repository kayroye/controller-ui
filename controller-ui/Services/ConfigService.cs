using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using controller_ui.Models;

namespace controller_ui.Services
{
    public sealed class ConfigService
    {
        private static readonly string ConfigFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "controller-ui");

        private static readonly string ConfigPath = Path.Combine(ConfigFolder, "tiles.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public List<TileItem> LoadTiles()
        {
            if (!File.Exists(ConfigPath))
            {
                var defaults = GetDefaults();
                SaveTiles(defaults);
                return defaults;
            }

            try
            {
                var json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<List<TileItem>>(json, JsonOptions)
                    ?? GetDefaults();
            }
            catch
            {
                return GetDefaults();
            }
        }

        public void SaveTiles(List<TileItem> tiles)
        {
            Directory.CreateDirectory(ConfigFolder);
            var json = JsonSerializer.Serialize(tiles, JsonOptions);
            File.WriteAllText(ConfigPath, json);
        }

        private static List<TileItem> GetDefaults()
        {
            return new List<TileItem>
            {
                new() { Name = "Notepad",    Icon = "\uE70F", LaunchTarget = "notepad.exe",  Type = TileType.App },
                new() { Name = "Calculator", Icon = "\uE8EF", LaunchTarget = "calc.exe",     Type = TileType.App },
                new() { Name = "Explorer",   Icon = "\uE8B7", LaunchTarget = "explorer.exe", Type = TileType.App },
                new() { Name = "Settings",   Icon = "\uE713", LaunchTarget = "ms-settings:",  Type = TileType.App },
                new() { Name = "Play Media", Icon = "\uE714", LaunchTarget = "",              Type = TileType.Media },
            };
        }
    }
}
