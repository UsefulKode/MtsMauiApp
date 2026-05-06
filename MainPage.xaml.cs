using MtsMauiApp.Items;
using MtsMauiApp.Pages;
using MtsMauiApp.DTOs;
using System.Net.Http.Json;


namespace MtsMauiApp
{
    public partial class MainPage : ContentPage
    {
        List<ShortProductDTO> allItems = new List<ShortProductDTO>();
        public MainPage()
        {
            InitializeComponent();
        }
        private async Task GetInventory()
        {
            using HttpClient client = new HttpClient();
            // Замените ПОРТ на тот, который проброшен для API (не 1433!)
            string url = "http://46.182.132.89:5000/api/phones";

            try
            {
                var phones = await client.GetFromJsonAsync<List<ProductItem>>(url);
                // Привязываем результат к списку на экране
                ProductList.ItemsSource = phones;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Сервер А не отвечает: {ex.Message}", "ОК");
            }
        }
        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            // Ваш код запроса к API здесь
            await DisplayAlert("Инфо", "Начинаю загрузку данных...", "ОК");
            await GetInventory();
        }
        private async void OnProductSelected(object sender, EventArgs e)
        {
            // 1. Получаем объект ShortProductDTO, на который нажал продавец
            var border = (Border)sender;
            var selectedItem = (ShortProductDTO)border.BindingContext;

            if (selectedItem != null)
            {
                // 2. Переходим на страницу деталей, передавая только ID товара
                await Navigation.PushAsync(new DetailsPage(selectedItem.Category, selectedItem.Id));
            }
        }
        private async Task LoadDataFromApi(string endpoint)
        {
            using HttpClient client = new HttpClient();
            // Используем ваш статический IP
            string url = $"http://46.182.132.89:5000/api/catalog/{endpoint}";

            try
            {
                var items = await client.GetFromJsonAsync<List<ShortProductDTO>>(url);

                if (items != null)
                {
                    allItems = items; // Сохраняем "оригинал"
                    ProductList.ItemsSource = allItems;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось загрузить {endpoint}: {ex.Message}", "ОК");
            }
        }
        private async void OnCategoryClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string category = button.Text;
            string endpoint = "";

            // 1. Если нажали "Аксессуары", показываем выбор
            if (category == "Аксессуары")
            {
                string action = await DisplayActionSheet("Что ищем?", "Отмена", null, "Чехлы", "Стекла/Пленки");

                endpoint = action switch
                {
                    "Чехлы" => "phcases",
                    "Стекла/Пленки" => "films",
                    _ => "" // Если нажали "Отмена"
                };
            }
            else
            {
                // 2. Для остальных кнопок используем ваш текущий switch
                endpoint = category switch
                {
                    "Смартфоны" => "phones",
                    "Планшеты" => "slates",
                    "Часы" => "watchs",
                    "Наушники" => "headsets",
                    "Ноутбуки" => "laptops",
                    "Телевизоры" => "tvs",
                    "Повербанки" => "powerbanks",
                    "Зарядки" => "chargers",
                    "Адаптеры" => "adapters",
                    "Флешки" => "flashs",
                    "Тарифы" => "tarifs",
                    _ => "phones"
                };
            }

            // 3. Запускаем загрузку, если выбор сделан
            if (!string.IsNullOrEmpty(endpoint))
            {
                await LoadDataFromApi(endpoint);
            }
        }
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(filter))
            {
                ProductList.ItemsSource = allItems; // Если поиск пустой, возвращаем всё
            }
            else
            {
                // Ищем совпадения в модели или бренде
                var filtered = allItems.Where(p =>
                    (p.Model?.ToLower().Contains(filter) ?? false) ||
                    (p.BrandName?.ToLower().Contains(filter) ?? false)
                ).ToList();

                ProductList.ItemsSource = filtered;
            }
        }

    }

}
