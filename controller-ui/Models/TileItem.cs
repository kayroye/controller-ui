using System;

namespace controller_ui.Models
{
    public enum TileType
    {
        App,
        Media
    }

    public sealed class TileItem
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = "\uE737";
        public string LaunchTarget { get; set; } = string.Empty;
        public TileType Type { get; set; } = TileType.App;
    }
}
