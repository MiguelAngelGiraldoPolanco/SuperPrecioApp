using SuperPrecioApp.Maui.Helpers;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Views {

    // Opciones "Listar productos" y "Buscar producto" del menú de consola
    public partial class ProductsPage : ContentPage {
        private readonly ProductService _productService;
        private List<ProductItem> _todos = new();

        public ProductsPage(ProductService productService) {
            InitializeComponent();
            _productService = productService;
        }

        protected override async void OnAppearing() {
            base.OnAppearing();

            // Solo se carga la primera vez que se abre la pestaña
            if (_todos.Count == 0) {
                await CargarAsync();
            }
        }

        private async Task CargarAsync() {
            Cargando.IsVisible = Cargando.IsRunning = true;

            try {
                await MauiDatabase.EnsureReadyAsync();

                var productos = await _productService.ObtenerTodosAsync();

                // GetLowestPrices no es async, así que se ejecuta en segundo plano para no congelar la pantalla
                var masBaratos = await Task.Run(() => BestPrices.GetLowestPrices());
                var mejorPorProducto = masBaratos.ToDictionary(h => h.Product.Id);

                _todos = productos
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductItem(p, mejorPorProducto.GetValueOrDefault(p.Id)))
                    .ToList();

                Filtrar(Buscador.Text);
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se han podido cargar los productos.\n{ex.Message}", "OK");
            }
            finally {
                Cargando.IsVisible = Cargando.IsRunning = false;
            }
        }

        private void OnBuscarTextChanged(object? sender, TextChangedEventArgs e) {
            Filtrar(e.NewTextValue);
        }

        private void Filtrar(string? texto) {
            var resultado = string.IsNullOrWhiteSpace(texto)
                ? _todos
                : _todos.Where(p => p.Name.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            ListaProductos.ItemsSource = resultado;
            Contador.Text = $"{resultado.Count} productos";
        }

        private async void OnProductoSeleccionado(object? sender, SelectionChangedEventArgs e) {
            if (e.CurrentSelection.FirstOrDefault() is not ProductItem item) {
                return;
            }

            // Se quita la selección para poder volver a pulsar el mismo producto
            ListaProductos.SelectedItem = null;

            await Shell.Current.GoToAsync(nameof(ProductDetailPage), new ShellNavigationQueryParameters {
                { ProductDetailPage.ParametroProducto, item.Product }
            });
        }
    }
}
