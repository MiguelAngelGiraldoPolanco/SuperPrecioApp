using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SuperPrecioApp.Maui.Mock;

// ============================================================
//  DATOS DE PRUEBA. Todo este archivo se puede borrar cuando
//  el compañero conecte los servicios reales (Core/Services).
// ============================================================

public static class Formato
{
    private static readonly CultureInfo Es = new("es-ES");
    public static string Euros(decimal d) => d.ToString("0.00", Es) + " €";
}

public record DemoSupermercado(string Nombre, string Icono, int NumProductos)
{
    public string Detalle => $"{NumProductos} productos";
}

public record DemoProducto(string Nombre, string Icono, decimal PrecioDesde)
{
    public string PrecioDesdeTexto => "desde " + Formato.Euros(PrecioDesde);
}

// Producto dentro de un supermercado concreto
public record DemoProductoEnSuper(string Nombre, string Icono, decimal Precio)
{
    public string PrecioTexto => Formato.Euros(Precio);
}

// Precio de un producto en un supermercado concreto
public record DemoPrecio(string Supermercado, string Icono, decimal Precio, bool EsMasBarato)
{
    public string PrecioTexto => Formato.Euros(Precio);
}

public class DemoCartItem : INotifyPropertyChanged
{
    public string Nombre { get; init; } = "";
    public string Icono { get; init; } = "";
    public decimal PrecioUnitario { get; init; }

    private int _cantidad;
    public int Cantidad
    {
        get => _cantidad;
        set
        {
            if (_cantidad == value) return;
            _cantidad = value;
            OnChanged();
            OnChanged(nameof(Subtotal));
            OnChanged(nameof(SubtotalTexto));
        }
    }

    public decimal Subtotal => PrecioUnitario * Cantidad;
    public string PrecioUnitarioTexto => Formato.Euros(PrecioUnitario) + " / ud.";
    public string SubtotalTexto => Formato.Euros(Subtotal);

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public static class MockData
{
    private static readonly (string Nombre, string Icono)[] Supers =
    {
        ("Mercadona", "🟢"),
        ("Carrefour", "🔵"),
        ("Lidl",      "🟡"),
        ("Dia",       "🔴"),
        ("Alcampo",   "🟠"),
    };

    // Precios en el mismo orden que Supers
    private static readonly (string Nombre, string Icono, decimal[] Precios)[] Prods =
    {
        ("Leche entera 1 L",     "🥛", new[] { 0.89m, 1.05m, 0.85m, 0.95m, 0.99m }),
        ("Huevos docena",        "🥚", new[] { 2.45m, 2.79m, 2.39m, 2.59m, 2.65m }),
        ("Pan de molde",         "🍞", new[] { 1.35m, 1.69m, 1.19m, 1.45m, 1.55m }),
        ("Arroz 1 kg",           "🍚", new[] { 1.25m, 1.49m, 1.15m, 1.35m, 1.39m }),
        ("Aceite de oliva 1 L",  "🫒", new[] { 8.95m, 9.49m, 8.79m, 9.25m, 9.35m }),
        ("Manzanas 1 kg",        "🍎", new[] { 2.10m, 2.39m, 1.99m, 2.25m, 2.29m }),
        ("Espaguetis 500 g",     "🍝", new[] { 0.99m, 1.19m, 0.89m, 1.05m, 1.09m }),
        ("Tomate frito",         "🍅", new[] { 1.10m, 1.39m, 0.99m, 1.19m, 1.25m }),
    };

    public static List<DemoSupermercado> GetSupermercados()
        => Supers.Select(s => new DemoSupermercado(s.Nombre, s.Icono, Prods.Length)).ToList();

    public static List<DemoProducto> GetProductos()
        => Prods.Select(p => new DemoProducto(p.Nombre, p.Icono, p.Precios.Min())).ToList();

    public static List<DemoProductoEnSuper> GetProductosDeSuper(string supermercado)
    {
        var idx = Array.FindIndex(Supers, s => s.Nombre == supermercado);
        if (idx < 0) idx = 0;
        return Prods.Select(p => new DemoProductoEnSuper(p.Nombre, p.Icono, p.Precios[idx])).ToList();
    }

    public static List<DemoPrecio> GetPreciosDeProducto(string producto)
    {
        var p = Prods.FirstOrDefault(x => x.Nombre == producto);
        if (p.Precios is null) p = Prods[0];
        var min = p.Precios.Min();
        return Supers.Select((s, i) => new DemoPrecio(s.Nombre, s.Icono, p.Precios[i], p.Precios[i] == min)).ToList();
    }

    public static ObservableCollection<DemoCartItem> GetCarro() => new()
    {
        new DemoCartItem { Nombre = "Leche entera 1 L", Icono = "🥛", PrecioUnitario = 0.85m, Cantidad = 6 },
        new DemoCartItem { Nombre = "Huevos docena",    Icono = "🥚", PrecioUnitario = 2.39m, Cantidad = 1 },
        new DemoCartItem { Nombre = "Pan de molde",     Icono = "🍞", PrecioUnitario = 1.19m, Cantidad = 2 },
        new DemoCartItem { Nombre = "Manzanas 1 kg",    Icono = "🍎", PrecioUnitario = 1.99m, Cantidad = 3 },
    };
}
