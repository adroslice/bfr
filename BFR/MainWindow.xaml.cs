using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BFR
{
    public partial class MainWindow : Window
    {
        public MainWindow() =>
            InitializeComponent();

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
            DataContext = this;
        }
    }
}