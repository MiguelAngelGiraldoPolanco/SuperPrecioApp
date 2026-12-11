namespace SuperPrecioApp.Maui.Helpers {

    public static class Texto {

        // "mercadona" -> "Mercadona"
        public static string Capitalizar(string? texto) {
            if (string.IsNullOrWhiteSpace(texto)) {
                return string.Empty;
            }

            texto = texto.Trim();
            return char.ToUpper(texto[0]) + texto[1..];
        }
    }
}
