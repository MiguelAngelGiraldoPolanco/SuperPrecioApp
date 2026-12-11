using System.Globalization;
using SuperPrecioApp.Services;

namespace SuperPrecioApp.Maui.Helpers {

    // Una línea de lista_compra.txt ya separada en sus partes
    public class ShoppingListItem {
        public int Index { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal? Price { get; init; }
        public string Supermarket { get; init; } = string.Empty;

        public string PriceText => Price is null ? string.Empty : $"{Price:0.00} €";
    }

    // Lee y escribe la lista de la compra usando el mismo txt y el mismo formato que la consola:
    // "Nombre - 1,23€ - mercadona"
    public static class ShoppingList {

        private static string Ruta => Path.Combine(Directory.GetCurrentDirectory(), BestPrices.getPathTxt());

        public static void Add(string producto, decimal precio, string supermercado) {
            BestPrices.InsertIntoTxt($"{producto} - {precio}€ - {supermercado}");
        }

        public static List<ShoppingListItem> Load() {
            if (!File.Exists(Ruta)) {
                return new List<ShoppingListItem>();
            }

            string[] lineas = File.ReadAllLines(Ruta);
            List<ShoppingListItem> items = new();

            for (int i = 0; i < lineas.Length; i++) {
                if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                items.Add(Parse(i, lineas[i]));
            }

            return items;
        }

        // Borra una línea concreta (Index es el número de línea del txt)
        public static void RemoveAt(int index) {
            if (!File.Exists(Ruta)) return;

            List<string> lineas = File.ReadAllLines(Ruta).ToList();
            if (index < 0 || index >= lineas.Count) return;

            lineas.RemoveAt(index);
            File.WriteAllLines(Ruta, lineas);
        }

        public static void Clear() {
            if (File.Exists(Ruta)) {
                File.Delete(Ruta);
            }
        }

        private static ShoppingListItem Parse(int index, string linea) {
            string[] partes = linea.Split(" - ");

            // Si la línea no tiene el formato esperado la mostramos tal cual
            if (partes.Length < 3) {
                return new ShoppingListItem { Index = index, Name = linea.Trim() };
            }

            // El nombre puede llevar " - " dentro, por eso precio y súper se cogen por el final
            string supermercado = partes[^1].Trim();
            string textoPrecio = partes[^2].Replace("€", "").Trim();
            string nombre = string.Join(" - ", partes[..^2]).Trim();

            return new ShoppingListItem {
                Index = index,
                Name = nombre,
                Price = LeerDecimal(textoPrecio),
                Supermarket = Texto.Capitalizar(supermercado)
            };
        }

        // Acepta "1,23" y "1.23"
        private static decimal? LeerDecimal(string texto) {
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal valor)) return valor;
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor)) return valor;
            return null;
        }
    }
}
