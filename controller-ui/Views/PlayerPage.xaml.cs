using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Media.Core;
using Windows.Storage.Pickers;

namespace controller_ui.Views
{
    public sealed partial class PlayerPage : Page
    {
        public PlayerPage()
        {
            InitializeComponent();
        }

        private async void PickFileButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".mp4");
            picker.FileTypeFilter.Add(".mkv");
            picker.FileTypeFilter.Add(".avi");
            picker.FileTypeFilter.Add(".wmv");
            picker.FileTypeFilter.Add(".mp3");
            picker.FileTypeFilter.Add(".flac");
            picker.FileTypeFilter.Add(".wav");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSingleFileAsync();
            if (file != null)
            {
                PickerPanel.Visibility = Visibility.Collapsed;
                MediaPlayerControl.Source = MediaSource.CreateFromStorageFile(file);
                MediaPlayerControl.MediaPlayer.Play();
            }
        }

        private void Page_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Escape)
            {
                GoBack();
                e.Handled = true;
            }
        }

        public void GoBack()
        {
            CleanupMedia();
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private void CleanupMedia()
        {
            if (MediaPlayerControl.MediaPlayer != null)
            {
                if (MediaPlayerControl.MediaPlayer.PlaybackSession.CanPause)
                {
                    MediaPlayerControl.MediaPlayer.Pause();
                }

                var source = MediaPlayerControl.Source;
                MediaPlayerControl.Source = null;

                if (source is MediaSource mediaSource)
                {
                    mediaSource.Dispose();
                }
            }
        }
    }
}
