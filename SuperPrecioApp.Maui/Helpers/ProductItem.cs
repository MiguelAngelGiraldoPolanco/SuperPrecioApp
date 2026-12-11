using SuperPrecioApp.Models;

namespace SuperPrecioApp.Maui.Helpers {

    // Un producto tal y como se pinta en las listas: el producto y su precio más barato
    public class ProductItem {
        public Product Product { get; }
        public decimal? BestPrice { get; }
        public string BestSupermarket { get; }

        public ProductItem(Product product, HistoricalPrice? mejorPrecio) {
            Product = product;
            BestPrice = mejorPrecio?.Price;
            BestSupermarket = Texto.Capitalizar(mejorPrecio?.Supermarket?.Name);
        }

        public string Name => Product.Name;

        public string Subtitle {
            get {
                string grupo = Texto.Capitalizar(Product.Group);
                return string.IsNullOrEmpty(Product.Unit) ? grupo : $"{grupo} · por {Product.Unit}";
            }
        }

        public string PriceText => BestPrice is null ? "Sin precio" : $"{BestPrice:0.00} €";

        public string SupermarketText => BestPrice is null ? string.Empty : $"en {BestSupermarket}";
    }
}
