namespace SuperPrecioApp.Maui.Views.Controls;

public partial class BottomBar : ContentView
{
    // Pestaña activa: "Inicio", "Supermercados", "Productos", "Carro" o "Perfil"
    public static readonly BindableProperty SeleccionadaProperty =
        BindableProperty.Create(
            nameof(Seleccionada),
            typeof(string),
            typeof(BottomBar),
            string.Empty,
            propertyChanged: (bindable, _, _) => ((BottomBar)bindable).Actualizar());

    public string Seleccionada
    {
        get => (string)GetValue(SeleccionadaProperty);
        set => SetValue(SeleccionadaProperty, value);
    }

    public BottomBar()
    {
        InitializeComponent();
        Actualizar();
    }

    private void Actualizar()
    {
        var recursos = Application.Current?.Resources;
        if (recursos is null) return;

        var activo = (Color)recursos["SpAcento"];
        var inactivo = (Color)recursos["SpTextoSuave"];

        Pintar(TxtInicio, IconInicio, Seleccionada == "Inicio", activo, inactivo);
        Pintar(TxtSupermercados, IconSupermercados, Seleccionada == "Supermercados", activo, inactivo);
        Pintar(TxtProductos, IconProductos, Seleccionada == "Productos", activo, inactivo);
        Pintar(TxtCarro, IconCarro, Seleccionada == "Carro", activo, inactivo);
        Pintar(TxtPerfil, IconPerfil, Seleccionada == "Perfil", activo, inactivo);
    }

    private static void Pintar(Label texto, Label icono, bool activo, Color on, Color off)
    {
        texto.TextColor = activo ? on : off;
        texto.FontAttributes = activo ? FontAttributes.Bold : FontAttributes.None;
        icono.Opacity = activo ? 1 : 0.6;
    }

    // Se navega siempre a la raíz de la pestaña: si estás en una vista de detalle
    // (p. ej. productos de un súper), volver a pulsar su pestaña te devuelve a la lista.
    private async void OnTabTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is string destino)
            await Shell.Current.GoToAsync($"//{destino}");
    }
}
