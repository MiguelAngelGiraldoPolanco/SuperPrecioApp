namespace SuperPrecioApp.Maui.Helpers {

    // Prepara la base de datos para la app MAUI sin tocar el proyecto Core.
    //
    // AppDbContext busca la BD en "<carpeta actual>/../data/superprecio.db" y BestPrices
    // guarda la lista de la compra en "<carpeta actual>/lista_compra.txt".
    // En una app (sobre todo en Android) esas rutas no existen, así que:
    //   1. Copiamos superprecio.db (incluida en la app) a <AppData>/data/
    //   2. Ponemos como carpeta actual <AppData>/app/
    // Así "../data/superprecio.db" apunta a la copia y la lista se guarda en <AppData>/app/.
    public static class MauiDatabase {
        private static Task? _preparada;

        // Se puede llamar desde todas las páginas: solo prepara la BD la primera vez
        public static Task EnsureReadyAsync() {
            return _preparada ??= PrepararAsync();
        }

        private static async Task PrepararAsync() {
            try {
                string raiz = FileSystem.AppDataDirectory;
                string carpetaDatos = Path.Combine(raiz, "data");
                string carpetaApp = Path.Combine(raiz, "app");

                Directory.CreateDirectory(carpetaDatos);
                Directory.CreateDirectory(carpetaApp);

                string rutaBd = Path.Combine(carpetaDatos, "superprecio.db");

                // Solo se copia la primera vez para no machacar los datos guardados
                if (!File.Exists(rutaBd)) {
                    using Stream origen = await FileSystem.OpenAppPackageFileAsync("superprecio.db");
                    using FileStream destino = File.Create(rutaBd);
                    await origen.CopyToAsync(destino);
                }

                Directory.SetCurrentDirectory(carpetaApp);
            }
            catch {
                _preparada = null;   // si falla, se vuelve a intentar la próxima vez
                throw;
            }
        }
    }
}
