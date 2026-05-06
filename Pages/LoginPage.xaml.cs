namespace MtsMauiApp.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Здесь позже добавим запрос к API (проверку в таблице User)
        // А пока — просто переходим на главный экран
        await Navigation.PushAsync(new MainPage());
    }
}