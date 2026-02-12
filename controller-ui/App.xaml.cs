using Microsoft.UI.Xaml;

namespace controller_ui
{
    public partial class App : Application
    {
        private static Window? _window;

        public static Window MainWindow => _window!;

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
