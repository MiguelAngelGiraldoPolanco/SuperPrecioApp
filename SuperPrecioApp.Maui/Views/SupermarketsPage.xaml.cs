using SuperPrecioApp.Maui.Helpers;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Views {

    // Un supermercado en la fila de arriba, con cuántos productos son más baratos allí
    public class SupermarketChip {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public int Count { get; init; }

        public string CountText => Count == 1 ? "1 producto" : $"{Count} productos";
    }

    // Opción "Listar supermercados" del menú de consola.
    // Al elegir uno se ven los productos que son más baratos en ese supermercado
    // (lo mismo que hacía ShowAllProducts en la consola, agrupando por supermercado).
    public partial class SupermarketsPage : ContentPage {
        private readonly SupermarketService _supermarketService;
        private List<ProductItem> _masBaratos = new();
        private Dictionary<int, int> _supermercadoDeProducto = new();

        public SupermarketsPage(SupermarketService supermarketService) {
            InitializeComponent();
            _supermarketService = supermarketService;
        }

        protected override async void OnAppearing() {
            base.OnAppearing();

            if (ListaSupermercados.ItemsSource is null) {
                await CargarAsync();
            }
        }

        private async Task CargarAsync() {
            Cargando.IsVisible = Cargando.IsRunning = true;

            try {
                await MauiDatabase.EnsureReadyAsync();

                var supermercados = await _supermarketService.ObtenerTodosAsync();
                var masBaratos = await Task.Run(() => BestPrices.GetLowestPrices());

                _masBaratos = masBaratos
                    .OrderBy(h => h.Product.Name)
                    .Select(h => new ProductItem(h.Product, h))
                    .ToList();

                // Para saber en qué supermercado es más barato cada producto
                _supermercadoDeProducto = masBaratos.ToDictionary(h => h.Product.Id, h => h.SupermarketId);

                var chips = supermercados
                    .Select(s => new SupermarketChip {
                        Id = s.Id,
                        Name = Texto.Capitalizar(s.Name),
                        Count = masBaratos.Count(h => h.SupermarketId == s.Id)
                    })
                    .OrderByDescending(c => c.Count)
                    .ToList();

                ListaSupermercados.ItemsSource = chips;

                // Se selecciona el primero para que la pantalla no salga vacía
                if (chips.Count > 0) {
                    ListaSupermercados.SelectedItem = chips[0];
                }
                else {
                    TituloProductos.Text = "No hay supermercados registrados.";
                }
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se han podido cargar los supermercados.\n{ex.Message}", "OK");
            }
            finally {
                Cargando.IsVisible = Cargando.IsRunning = false;
            }
        }

        private void OnSupermercadoSeleccionado(object? sender, SelectionChangedEventArgs e) {
            if (e.CurrentSelection.FirstOrDefault() is not SupermarketChip chip) {
                return;
            }

            ListaProductos.ItemsSource = _masBaratos
                .Where(p => _supermercadoDeProducto.GetValueOrDefault(p.Product.Id) == chip.Id)
                .ToList();

            TituloProductos.Text = $"Productos más baratos en {chip.Name}";
        }

        private async void OnProductoSeleccionado(object? sender, SelectionChangedEventArgs e) {
            if (e.CurrentSelection.FirstOrDefault() is not ProductItem item) {
                return;
            }

            ListaProductos.SelectedItem = null;

            await Shell.Current.GoToAsync(nameof(ProductDetailPage), new ShellNavigationQueryParameters {
                { ProductDetailPage.ParametroProducto, item.Product }
            });
        }
    }
}
