namespace SuperPrecioApp.Maui.Helpers {

    // Una fila del historial: fecha, precio y cuánto ha cambiado respecto al precio anterior
    public class HistoryRow {
        public DateTime Date { get; init; }
        public decimal Price { get; init; }
        public decimal? Change { get; init; }   // null en el registro más antiguo

        public string DateText => Date.ToString("dd/MM/yyyy");
        public string PriceText => $"{Price:0.00} €";

        public string ChangeText {
            get {
                if (Change is null || Change == 0) return "=";
                return Change > 0 ? $"▲ {Change:0.00} €" : $"▼ {Math.Abs(Change.Value):0.00} €";
            }
        }

        // Rojo si sube, verde si baja, gris si se queda igual
        public Color ChangeColor {
            get {
                if (Change is null || Change == 0) return Colors.Gray;
                return Change > 0 ? Color.FromArgb("#D32F2F") : Color.FromArgb("#2E7D32");
            }
        }
    }
}
