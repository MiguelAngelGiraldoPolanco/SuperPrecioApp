namespace SuperPrecioApp.Maui.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnSupermercadosTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//Supermercados");

    private async void OnProductosTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//Productos");
}
