using System.Net.Http;
using System.Net.Http.Json;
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

namespace DartsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private async Task LoadPlayers()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts>>(url);
                dataGrid.ItemsSource = data;

            }
            catch (OperationCanceledException ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void kijeloles(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                Darts d = dataGrid.SelectedItem as Darts;
                kep.Source = new BitmapImage(new Uri(d.image_url));
                nev.Content = d.name;
            }
        }
    }


}