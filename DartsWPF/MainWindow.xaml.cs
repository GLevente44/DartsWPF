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

        private async void LoadPlayers()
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
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    kep.Source = new BitmapImage(new Uri(d.image_url));
                    nev.Content = d.name;

                }
                catch (OperationCanceledException ex)
                {

                    MessageBox.Show(ex.Message);
                }

            }
        }

        private async void ujJatekos(object sender, RoutedEventArgs e)
        {
            try 
            {
                Darts ujjatekos = new Darts(-1, "Kancsó Jancsó", "1967-06-07", 67, "\"https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ4gwRYGh90AClWFiPkAisa-EtPNcgN2d_itTPvc7WtLmO7Fa-b6nX0ULpcsb3rgn1hvO0BWfCsmmfHserqLh0u_uoeHDgOxsLD0yoh6iEq&s=10\"", "https://media.tenor.com/3LOQWLr35IEAAAAe/goofy-ahh-goofy-ahh-pictures.png");
                var r = await client.PostAsJsonAsync(url, ujjatekos);

            }
            catch (OperationCanceledException ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private async void Torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.DeleteAsync(url + $"/{d.id}");

                }
                catch (OperationCanceledException ex)
                {

                    MessageBox.Show(ex.Message);
                }

            }
        }

        private async void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}",d);

                }
                catch (OperationCanceledException ex)
                {

                    MessageBox.Show(ex.Message);
                }

            }
        }
    }


}