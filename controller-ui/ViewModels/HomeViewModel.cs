using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using controller_ui.Models;
using controller_ui.Services;

namespace controller_ui.ViewModels
{
    public sealed class HomeViewModel : INotifyPropertyChanged
    {
        private readonly ConfigService _configService = new();
        private readonly LauncherService _launcherService = new();

        private string _statusMessage = string.Empty;

        public ObservableCollection<TileItem> Tiles { get; } = new();

        public string StatusMessage
        {
            get => _statusMessage;
            private set { _statusMessage = value; OnPropertyChanged(); }
        }

        public HomeViewModel()
        {
            LoadTiles();
        }

        private void LoadTiles()
        {
            Tiles.Clear();
            foreach (var tile in _configService.LoadTiles())
            {
                Tiles.Add(tile);
            }
        }

        public TileInvokeResult InvokeTile(TileItem tile)
        {
            if (tile.Type == TileType.Media)
            {
                return TileInvokeResult.NavigateToPlayer;
            }

            var (success, error) = _launcherService.Launch(tile);
            StatusMessage = success ? $"Launched {tile.Name}" : $"Failed: {error}";
            return success ? TileInvokeResult.Launched : TileInvokeResult.Error;
        }

        public void ClearStatus()
        {
            StatusMessage = string.Empty;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public enum TileInvokeResult
    {
        Launched,
        NavigateToPlayer,
        Error
    }
}
