using System;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using controller_ui.Services;
using controller_ui.Views;

namespace controller_ui
{
    public sealed partial class MainWindow : Window
    {
        private GamepadService? _gamepadService;

        public MainWindow()
        {
            InitializeComponent();
            ConfigureFullScreen();
            RootFrame.Navigate(typeof(HomePage));
            _gamepadService = new GamepadService(DispatcherQueue);
            _gamepadService.ActionTriggered += OnGamepadAction;
            RootFrame.KeyDown += RootFrame_KeyDown;
        }

        private void ConfigureFullScreen()
        {
            var presenter = AppWindow.Presenter as OverlappedPresenter;
            if (presenter != null)
            {
                presenter.SetBorderAndTitleBar(false, false);
                presenter.Maximize();
            }
        }

        private void RootFrame_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            switch (e.Key)
            {
                case Windows.System.VirtualKey.Escape:
                case Windows.System.VirtualKey.GamepadB:
                    HandleBack();
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.Enter:
                case Windows.System.VirtualKey.GamepadA:
                    HandleAccept();
                    e.Handled = true;
                    break;
                case Windows.System.VirtualKey.F11:
                    ToggleFullScreen();
                    e.Handled = true;
                    break;
            }
        }

        private void OnGamepadAction(SemanticAction action)
        {
            switch (action)
            {
                case SemanticAction.Up:
                    TryMoveFocusInContent(FocusNavigationDirection.Up);
                    break;
                case SemanticAction.Down:
                    TryMoveFocusInContent(FocusNavigationDirection.Down);
                    break;
                case SemanticAction.Left:
                    TryMoveFocusInContent(FocusNavigationDirection.Left);
                    break;
                case SemanticAction.Right:
                    TryMoveFocusInContent(FocusNavigationDirection.Right);
                    break;
                case SemanticAction.Accept:
                    HandleAccept();
                    break;
                case SemanticAction.Back:
                    HandleBack();
                    break;
            }
        }

        private void TryMoveFocusInContent(FocusNavigationDirection direction)
        {
            var options = new FindNextElementOptions
            {
                SearchRoot = Content.XamlRoot.Content
            };
            FocusManager.TryMoveFocus(direction, options);
        }

        private void HandleAccept()
        {
            if (RootFrame.Content is HomePage home)
            {
                home.InvokeSelectedTile();
            }
            else if (FocusManager.GetFocusedElement(Content.XamlRoot) is Button btn)
            {
                var peer = new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(btn);
                var invokeProvider = peer.GetPattern(Microsoft.UI.Xaml.Automation.Peers.PatternInterface.Invoke)
                    as Microsoft.UI.Xaml.Automation.Provider.IInvokeProvider;
                invokeProvider?.Invoke();
            }
        }

        private void HandleBack()
        {
            if (RootFrame.Content is PlayerPage player)
            {
                player.GoBack();
            }
        }

        private void ToggleFullScreen()
        {
            if (AppWindow.Presenter.Kind == AppWindowPresenterKind.FullScreen)
            {
                AppWindow.SetPresenter(AppWindowPresenterKind.Default);
            }
            else
            {
                AppWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
            }
        }
    }
}
