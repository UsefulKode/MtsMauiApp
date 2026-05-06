using MtsMauiApp.DTOs; // Путь к вашим новым DTO
using System.Net.Http.Json;

namespace MtsMauiApp.Pages;

public partial class DetailsPage : ContentPage
{
    private readonly int _productId;
    private readonly string _category;

    public DetailsPage( string category, int id)
    {
        InitializeComponent();
        _productId = id;
        _category = category;
    }

    // Этот метод сработает при открытии страницы
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProductDetails();
    }

    private async Task LoadProductDetails()
    {
        using HttpClient client = new HttpClient();
        // Замените IP на ваш актуальный
        string url = $"http://46.182.132.89:5000/api/catalog/{_category}/{_productId}";

        try
        {
            var product = await client.GetFromJsonAsync<FullProductDTO>(url);
            if (product != null)
            {
                BindingContext = product;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", "Не удалось загрузить данные товара", "OK");
        }
    }
}