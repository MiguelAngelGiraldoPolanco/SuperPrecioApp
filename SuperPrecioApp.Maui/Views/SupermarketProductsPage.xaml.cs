using SuperPrecioApp.Maui.Mock;

namespace SuperPrecioApp.Maui.Views;

// Recibe ?nombre=Mercadona desde la lista de supermercados
[QueryProperty(nameof(Nombre), "nombre")]
public partial class SupermarketProductsPage : ContentPage
{
    private string _nombre = "";

    public string Nombre
    {
        get => _nombre;
        set
        {
            _nombre = value;
            Titulo.Text = value;
            // TODO (compañero): sustituir por los productos reales de este supermercado
            Lista.ItemsSource = MockData.GetProductosDeSuper(value);
        }
    }

    public SupermarketProductsPage()
    {
        InitializeComponent();
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
