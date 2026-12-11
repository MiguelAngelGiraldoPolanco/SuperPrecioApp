using SuperPrecioApp.Maui.Helpers;
using SuperPrecioApp.Models;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Views {

    // Opción "Historial de precios" del menú de consola:
    // se elige producto y supermercado y se ven todos sus precios por fecha
    public partial class HistoryPage : ContentPage {
        private readonly ProductService _productService;
        private readonly SupermarketService _supermarketService;
        private readonly HistoricalPriceService _historicalPriceService;

        private List<Product> _productos = new();
        private List<Supermarket> _supermercados = new();

        public HistoryPage(ProductService productService,
                           SupermarketService supermarketService,
                           HistoricalPriceService historicalPriceService) {
            InitializeComponent();
            _productService = productService;
            _supermarketService = supermarketService;
            _historicalPriceService = historicalPriceService;
        }

        protected override async void OnAppearing() {
            base.OnAppearing();

            if (_productos.Count > 0) return;

            try {
                await MauiDatabase.EnsureReadyAsync();

                _productos = (await _productService.ObtenerTodosAsync()).OrderBy(p => p.Name).ToList();
                _supermercados = (await _supermarketService.ObtenerTodosAsync()).OrderBy(s => s.Name).ToList();

                // Los Picker muestran textos; la posición elegida nos dice qué producto/súper es
                SelectorProducto.ItemsSource = _productos.Select(p => p.Name).ToList();
                SelectorSupermercado.ItemsSource = _supermercados.Select(s => Texto.Capitalizar(s.Name)).ToList();
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se han podido cargar los datos.\n{ex.Message}", "OK");
            }
        }

        private async void OnConsultarClicked(object? sender, EventArgs e) {
            if (SelectorProducto.SelectedIndex < 0 || SelectorSupermercado.SelectedIndex < 0) {
                await DisplayAlertAsync("Historial", "Elige un producto y un supermercado.", "OK");
                return;
            }

            Product producto = _productos[SelectorProducto.SelectedIndex];
            Supermarket supermercado = _supermercados[SelectorSupermercado.SelectedIndex];

            try {
                // Viene ordenado de más reciente a más antiguo
                var historial = await _historicalPriceService
                    .ObtenerHistorialDePreciosPorProductoYSupermercadoAsync(producto.Id, supermercado.Id);

                List<HistoryRow> filas = new();

                for (int i = 0; i < historial.Count; i++) {
                    // El cambio se calcula respecto al registro anterior en el tiempo (el siguiente de la lista)
                    decimal? cambio = i + 1 < historial.Count
                        ? historial[i].Price - historial[i + 1].Price
                        : null;

                    filas.Add(new HistoryRow {
                        Date = historial[i].Date,
                        Price = historial[i].Price,
                        Change = cambio
                    });
                }

                ListaHistorial.ItemsSource = filas;
                MostrarResumen(filas);

                if (filas.Count == 0) {
                    MensajeVacio.Text = $"No hay precios de {producto.Name} en {Texto.Capitalizar(supermercado.Name)}.";
                }
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se ha podido cargar el historial.\n{ex.Message}", "OK");
            }
        }

        private void MostrarResumen(List<HistoryRow> filas) {
            Resumen.IsVisible = filas.Count > 0;
            if (filas.Count == 0) return;

            ActualLabel.Text = filas[0].PriceText;
            MinimoLabel.Text = $"{filas.Min(f => f.Price):0.00} €";
            MaximoLabel.Text = $"{filas.Max(f => f.Price):0.00} €";
        }
    }
}
