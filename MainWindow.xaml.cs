using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace webview
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        public async void WebBuilder()
        {
            var path = System.IO.Path.Combine(Environment.CurrentDirectory, "MyPage.html");
            embeddedWBControl.Source = new Uri(path);
        }

        public void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            WebBuilder();
        }
    }
}