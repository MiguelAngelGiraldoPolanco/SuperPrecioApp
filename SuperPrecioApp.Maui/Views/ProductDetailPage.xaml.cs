using SuperPrecioApp.Maui.Helpers;
using SuperPrecioApp.Models;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Views {

    // Detalle de un producto: precio actual en cada supermercado y botón para añadir el más barato a la lista.
    // Se abre con: Shell.Current.GoToAsync(nameof(ProductDetailPage), parámetros con el Product)
    public partial class ProductDetailPage : ContentPage, IQueryAttributable {
        public const string ParametroProducto = "Product";

        private readonly HistoricalPriceService _historicalPriceService;
        private readonly SupermarketService _supermarketService;

        private Product? _producto;
        private SupermarketPrice? _mejorPrecio;

        public ProductDetailPage(HistoricalPriceService historicalPriceService, SupermarketService supermarketService) {
            InitializeComponent();
            _historicalPriceService = historicalPriceService;
            _supermarketService = supermarketService;
        }

        // Recibe el producto que se ha pulsado en la lista
        public void ApplyQueryAttributes(IDictionary<string, object> query) {
            if (query.TryGetValue(ParametroProducto, out object? valor) && valor is Product producto) {
                _producto = producto;

                Title = producto.Name;
                NombreLabel.Text = producto.Name;
                DatosLabel.Text = string.IsNullOrEmpty(producto.Unit)
                    ? Texto.Capitalizar(producto.Group)
                    : $"{Texto.Capitalizar(producto.Group)} · precio por {producto.Unit}";

                _ = CargarPreciosAsync();
            }
        }

        private async Task CargarPreciosAsync() {
            if (_producto is null) return;

            Cargando.IsVisible = Cargando.IsRunning = true;

            try {
                await MauiDatabase.EnsureReadyAsync();

                // Último precio de este producto en cada supermercado
                var precios = await _historicalPriceService.ObtenerHistorialDePreciosPorProductoAsync(_producto.Id);

                // El historial no trae el nombre del supermercado, así que lo buscamos por Id
                var supermercados = (await _supermarketService.ObtenerTodosAsync())
                    .ToDictionary(s => s.Id, s => s.Name);

                var filas = precios
                    .OrderBy(h => h.Price)
                    .Select((h, i) => new SupermarketPrice {
                        Supermarket = Texto.Capitalizar(supermercados.GetValueOrDefault(h.SupermarketId, "Desconocido")),
                        Price = h.Price,
                        Date = h.Date,
                        IsBest = i == 0
                    })
                    .ToList();

                ListaPrecios.ItemsSource = filas;
                MostrarMejorPrecio(filas);
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se han podido cargar los precios.\n{ex.Message}", "OK");
            }
            finally {
                Cargando.IsVisible = Cargando.IsRunning = false;
            }
        }

        private void MostrarMejorPrecio(List<SupermarketPrice> filas) {
            _mejorPrecio = filas.FirstOrDefault();

            if (_mejorPrecio is null) {
                MejorPrecioTarjeta.IsVisible = false;
                AhorroLabel.IsVisible = false;
                return;
            }

            MejorPrecioTarjeta.IsVisible = true;
            MejorPrecioLabel.Text = _mejorPrecio.PriceText;
            MejorSuperLabel.Text = $"en {_mejorPrecio.Supermarket}";

            // Diferencia entre el más caro y el más barato
            if (filas.Count > 1) {
                decimal ahorro = filas[^1].Price - _mejorPrecio.Price;
                AhorroLabel.Text = $"Comprándolo en {_mejorPrecio.Supermarket} ahorras {ahorro:0.00} € frente a {filas[^1].Supermarket}.";
                AhorroLabel.IsVisible = ahorro > 0;
            }
            else {
                AhorroLabel.IsVisible = false;
            }
        }

        private async void OnAnadirClicked(object? sender, EventArgs e) {
            if (_producto is null || _mejorPrecio is null) return;

            try {
                ShoppingList.Add(_producto.Name, _mejorPrecio.Price, _mejorPrecio.Supermarket.ToLower());
                await DisplayAlertAsync("Lista de la compra", $"{_producto.Name} añadido a la lista.", "OK");
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se ha podido añadir a la lista.\n{ex.Message}", "OK");
            }
        }
    }
}
