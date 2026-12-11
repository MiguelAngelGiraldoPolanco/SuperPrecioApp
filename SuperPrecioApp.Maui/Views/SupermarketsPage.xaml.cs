using SuperPrecioApp.Maui.Mock;

namespace SuperPrecioApp.Maui.Views;

public partial class SupermarketsPage : ContentPage
{
    public SupermarketsPage()
    {
        InitializeComponent();
        // TODO (compañero): sustituir por los datos reales
        Lista.ItemsSource = MockData.GetSupermercados();
    }

    private async void OnItemTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: DemoSupermercado s })
            await Shell.Current.GoToAsync($"supermercadoproductos?nombre={Uri.EscapeDataString(s.Nombre)}");
    }

}
