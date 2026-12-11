using SuperPrecioApp.Maui.Helpers;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Views {

    // Opciones "Crear lista", "Ver lista" y "Borrar lista" del menú de consola.
    // Usa el mismo lista_compra.txt que la consola (a través de BestPrices).
    public partial class ShoppingListPage : ContentPage {

        public ShoppingListPage() {
            InitializeComponent();
        }

        // Se recarga cada vez que se entra, por si se han añadido productos desde el detalle
        protected override async void OnAppearing() {
            base.OnAppearing();

            try {
                await MauiDatabase.EnsureReadyAsync();
                Recargar();
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se ha podido cargar la lista.\n{ex.Message}", "OK");
            }
        }

        private void Recargar() {
            List<ShoppingListItem> items = ShoppingList.Load();

            ListaCompra.ItemsSource = items;

            decimal total = items.Sum(i => i.Price ?? 0);
            TotalLabel.Text = $"{total:0.00} €";
            ContadorLabel.Text = items.Count == 1 ? "1 producto · Total" : $"{items.Count} productos · Total";
            VaciarButton.IsEnabled = items.Count > 0;
        }

        private async void OnAnadirClicked(object? sender, EventArgs e) {
            string? nombre = ProductoEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(nombre)) {
                await DisplayAlertAsync("Lista de la compra", "Escribe el nombre del producto.", "OK");
                return;
            }

            try {
                // Busca el precio más barato igual que en la consola
                var mejor = await Task.Run(() => BestPrices.GetBestPrice(nombre));

                if (mejor is null) {
                    await DisplayAlertAsync("Producto no encontrado",
                        "Escribe el nombre exacto o búscalo en la pestaña Productos y añádelo desde su ficha.", "OK");
                    return;
                }

                ShoppingList.Add(mejor.Product.Name, mejor.Price, mejor.Supermarket.Name);
                ProductoEntry.Text = string.Empty;
                Recargar();
            }
            catch (Exception ex) {
                await DisplayAlertAsync("Error", $"No se ha podido añadir el producto.\n{ex.Message}", "OK");
            }
        }

        private void OnQuitarClicked(object? sender, EventArgs e) {
            // El botón está dentro de la plantilla, su BindingContext es el elemento de esa fila
            if (sender is Button { BindingContext: ShoppingListItem item }) {
                ShoppingList.RemoveAt(item.Index);
                Recargar();
            }
        }

        private async void OnVaciarClicked(object? sender, EventArgs e) {
            bool confirmar = await DisplayAlertAsync("Vaciar lista", "¿Seguro que quieres borrar toda la lista?", "Sí", "No");

            if (confirmar) {
                ShoppingList.Clear();
                Recargar();
            }
        }
    }
}
