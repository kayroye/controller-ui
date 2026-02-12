using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using controller_ui.Models;
using controller_ui.ViewModels;

namespace controller_ui.Views
{
    public sealed partial class HomePage : Page
    {
        private readonly HomeViewModel _viewModel = new();

        public HomePage()
        {
            InitializeComponent();
            TileGrid.ItemsSource = _viewModel.Tiles;
            _viewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(HomeViewModel.StatusMessage))
                    StatusText.Text = _viewModel.StatusMessage;
            };
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Set initial focus to the first tile for controller usability
            if (TileGrid.Items.Count > 0)
            {
                TileGrid.Focus(FocusState.Programmatic);
                var container = TileGrid.ContainerFromIndex(0) as Control;
                container?.Focus(FocusState.Programmatic);
            }
        }

        private void TileGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is TileItem tile)
            {
                var result = _viewModel.InvokeTile(tile);
                if (result == TileInvokeResult.NavigateToPlayer)
                {
                    Frame.Navigate(typeof(PlayerPage));
                }
            }
        }

        public void InvokeSelectedTile()
        {
            if (TileGrid.SelectedItem is TileItem tile)
            {
                var result = _viewModel.InvokeTile(tile);
                if (result == TileInvokeResult.NavigateToPlayer)
                {
                    Frame.Navigate(typeof(PlayerPage));
                }
            }
            else if (FocusManager.GetFocusedElement(XamlRoot) is FrameworkElement fe
                     && fe.DataContext is TileItem focusedTile)
            {
                var result = _viewModel.InvokeTile(focusedTile);
                if (result == TileInvokeResult.NavigateToPlayer)
                {
                    Frame.Navigate(typeof(PlayerPage));
                }
            }
        }
    }
}
