namespace SuperPrecioApp.Maui.Helpers {

    // Precio actual de un producto en un supermercado (pantalla de detalle)
    public class SupermarketPrice {
        public string Supermarket { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public DateTime Date { get; init; }
        public bool IsBest { get; init; }

        public string PriceText => $"{Price:0.00} €";
        public string DateText => $"Actualizado el {Date:dd/MM/yyyy}";
        public string BadgeText => IsBest ? "MÁS BARATO" : string.Empty;
    }
}
