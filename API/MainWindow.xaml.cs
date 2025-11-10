using System.Net.Http;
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
using ValidateNames_WPF.Models;

namespace API
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            private const ? JSON_PATH = "сюда вставляете адрес контроллера";
            private HttpClient _httpClient;
    
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var response = await _httpClient.GetStringAsync("api/user");
            ListView.ItemsSource = JsonConvert.DeserializeObject<List<User>>(response);
        }

   


        private void GetResBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SendResBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}