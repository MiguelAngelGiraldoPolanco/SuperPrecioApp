using SuperPrecioApp.Maui.Mock;

namespace SuperPrecioApp.Maui.Views;

public partial class ProductsPage : ContentPage
{
    public ProductsPage()
    {
        InitializeComponent();
        // TODO (compañero): sustituir por los productos reales
        Lista.ItemsSource = MockData.GetProductos();
    }

    private async void OnItemTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: DemoProducto p })
            await Shell.Current.GoToAsync($"productosupers?nombre={Uri.EscapeDataString(p.Nombre)}");
    }

}
