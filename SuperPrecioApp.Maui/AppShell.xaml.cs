using SuperPrecioApp.Maui.Views;

namespace SuperPrecioApp.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Vistas de detalle que se abren "encima" de las pestañas
        Routing.RegisterRoute("supermercadoproductos", typeof(SupermarketProductsPage));
        Routing.RegisterRoute("productosupers", typeof(ProductSupermarketsPage));
    }
}
