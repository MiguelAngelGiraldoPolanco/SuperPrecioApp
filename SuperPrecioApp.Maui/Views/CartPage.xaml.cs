using System.Collections.ObjectModel;
using SuperPrecioApp.Maui.Mock;

namespace SuperPrecioApp.Maui.Views;

public partial class CartPage : ContentPage
{
    private readonly ObservableCollection<DemoCartItem> _items;

    public CartPage()
    {
        InitializeComponent();

        // TODO (compañero): sustituir por el carro real del usuario
        _items = MockData.GetCarro();
        foreach (var item in _items)
            item.PropertyChanged += (_, _) => Recalcular();

        Lista.ItemsSource = _items;
        Recalcular();
    }

    private void OnMas(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: DemoCartItem item })
            item.Cantidad++;
    }

    private void OnMenos(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: DemoCartItem item }) return;

        if (item.Cantidad > 1) item.Cantidad--;
        else
        {
            _items.Remove(item);   // al llegar a 0 se quita del carro
            Recalcular();
        }
    }

    private void Recalcular()
    {
        var total = _items.Sum(i => i.Subtotal);
        var unidades = _items.Sum(i => i.Cantidad);
        Total.Text = Formato.Euros(total);
        Resumen.Text = unidades == 1 ? "1 producto" : $"{unidades} productos";
    }

    private async void OnFinalizar(object? sender, EventArgs e)
        => await DisplayAlert("Pendiente", "Aquí irá el final de la compra", "OK");
}
