using _246k_PR39.Models;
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

namespace _246k_PR39
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private static readonly HttpClient
            client = new()
            {
                BaseAddress = new Uri("http://172.16.0.13:5000/"),
                Timeout = TimeSpan.FromSeconds(10)
            };

        // Относительный маршрут
        // api/games


        public MainWindow()
        {
            InitializeComponent();
            client.DefaultRequestHeaders.Add("X-Student-Id", "student77");

            LoadAll();
        }


        async Task LoadAll()
        {
            var result = await client.
                GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment");

            if (result.Success == false)
            {
                MessageBox.Show(result.Message);
                return;
            }

            tableEq.ItemsSource = result.Data;

            FooterText.Text = $"Получено записей: {result.Data.Count}";

            var r_cat = await client.
                GetFromJsonAsync<ApiResponse<List<string>>>("api/categories");

            listCat.ItemsSource = r_cat.Data;
        }


        async private void GetAll_Click(object sender, RoutedEventArgs e)
        {
            LoadAll();
        }

        async private void FilterCat_Click(object sender, RoutedEventArgs e)
        {
            string cat = listCat.SelectedItem.ToString();
            var result = await client.
                GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ($"api/equipment/search?category={cat}");

            tableEq.ItemsSource = result.Data;
            FooterText.Text = $"Получено записей: {result.Data.Count}";
        }

        async private void FilterPrice_Click(object sender, RoutedEventArgs e)
        {
            int price = Convert.ToInt32(txtPrice.Text);

            var result = await client.
                GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ($"api/equipment/filter?maxPrice={price}");

            tableEq.ItemsSource = result.Data;
            FooterText.Text = $"Получено записей: {result.Data.Count}";
        }

        async private void About_Click(object sender, RoutedEventArgs e)
        {
            if (tableEq.SelectedItem is Equipment eq)
            {
                var result = await client.
                GetFromJsonAsync<ApiResponse<Equipment>>
                ($"api/equipment/{eq.Id}");

                MessageBox.Show($"{result.Data.Title}\n" +
                    $"{result.Data.Description}");
            }
        }


        async private void Add_Click(object sender, RoutedEventArgs e)
        {
      
        }

        async private void Edit_Click(object sender, RoutedEventArgs e)
        {
           
        }

        async private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (tableEq.SelectedItem is Equipment eq)
            {
                var response = await client.
                    DeleteAsync
                    ($"api/equipment/{eq.Id}");

                if ((int)response.StatusCode == 409)
                {
                    MessageBox.Show("Арендованные оборудования удалять нельзя");
                    return;
                }



                var result = await response.Content.
                      ReadFromJsonAsync<ApiResponse<object>>();

                if (result.Success == true)
                    MessageBox.Show(result.Message);
                LoadAll();
            }
        }


        

        private void tableEq_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tableEq.SelectedItem is Equipment eq)
            {
                TitleInput.Text = eq.Title;
                CategoryInput.Text = eq.Category;
                SerialInput.Text = eq.SerialNumber;
                DescriptionInput.Text = eq.Description;

            }
        }

    }
}