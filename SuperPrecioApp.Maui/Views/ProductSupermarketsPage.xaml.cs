using SuperPrecioApp.Maui.Mock;

namespace SuperPrecioApp.Maui.Views;

// Recibe ?nombre=Leche entera 1 L desde la lista de productos
[QueryProperty(nameof(Nombre), "nombre")]
public partial class ProductSupermarketsPage : ContentPage
{
    private List<DemoPrecio> _datos = new();
    private string _ordenarPor = "Precio";   // "Nombre" o "Precio"
    private bool _ascendente = true;

    private string _nombre = "";
    public string Nombre
    {
        get => _nombre;
        set
        {
            _nombre = value;
            Titulo.Text = value;
            // TODO (compañero): sustituir por los precios reales de este producto
            _datos = MockData.GetPreciosDeProducto(value);
            Aplicar();
        }
    }

    public ProductSupermarketsPage()
    {
        InitializeComponent();
        Aplicar();
    }

    private void OnOrdenarNombre(object? sender, TappedEventArgs e) => Cambiar("Nombre");
    private void OnOrdenarPrecio(object? sender, TappedEventArgs e) => Cambiar("Precio");

    // Pulsar el criterio activo invierte el orden; pulsar el otro lo selecciona
    private void Cambiar(string criterio)
    {
        if (_ordenarPor == criterio) _ascendente = !_ascendente;
        else { _ordenarPor = criterio; _ascendente = true; }
        Aplicar();
    }

    private void Aplicar()
    {
        IEnumerable<DemoPrecio> ordenado = _ordenarPor == "Precio"
            ? (_ascendente ? _datos.OrderBy(d => d.Precio) : _datos.OrderByDescending(d => d.Precio))
            : (_ascendente ? _datos.OrderBy(d => d.Supermercado) : _datos.OrderByDescending(d => d.Supermercado));

        Lista.ItemsSource = ordenado.ToList();

        var flecha = _ascendente ? " ↑" : " ↓";
        TxtNombre.Text = "Nombre" + (_ordenarPor == "Nombre" ? flecha : "");
        TxtPrecio.Text = "Precio" + (_ordenarPor == "Precio" ? flecha : "");

        Pintar(PillNombre, TxtNombre, _ordenarPor == "Nombre");
        Pintar(PillPrecio, TxtPrecio, _ordenarPor == "Precio");
    }

    private static void Pintar(Border pill, Label texto, bool activo)
    {
        var r = Application.Current!.Resources;
        pill.BackgroundColor = (Color)r[activo ? "SpAcento" : "SpTarjeta"];
        texto.TextColor = (Color)r[activo ? "SpFondoOscuro" : "SpTexto"];
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
