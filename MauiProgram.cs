using BibliotecaB.Helpers;
using BibliotecaB.Models;
using BibliotecaB.Pages;
using BibliotecaB.Repositorios;
using BibliotecaB.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BibliotecaB
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Define el nombre del archivo de base de datos
            const string dbFileName = "libros.db";

            // Obtiene la ruta al directorio de datos local de la aplica
            //
            // ción
            // Usamos FileSystem.AppDataDirectory para asegurar la persistencia y ubicación correcta en cada plataforma.
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, dbFileName);

            System.Diagnostics.Debug.WriteLine($"[DB PATH] Base de datos SQLite creada en: {dbPath}");

            // === CAMBIO CRUCIAL: Mover la configuración de la DB fuera del #if DEBUG ===
            // La configuración de la base de datos debe ser accesible tanto en DEBUG como en RELEASE
            builder.Services.AddDbContext<DataContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Servicios de Repositorios y ViewModels
            builder.Services.AddSingleton<LibroRespository>();
            builder.Services.AddTransient<CatalogoViewModel>();
            builder.Services.AddTransient<DetalleViewModel>();
            builder.Services.AddTransient<LibroCrudViewModel>();

            // Pages (Views)
            builder.Services.AddTransient<CatalogoPage>();
            builder.Services.AddTransient<DetallePage>();
            builder.Services.AddTransient<CrudPage>();

            var app = builder.Build();

            // ASEGURAR QUE LA DB EXISTA AL INICIO
            // Esto solo se ejecuta una vez al inicio de la aplicación para crear el archivo y las tablas.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                db.Database.EnsureCreated(); // EF Core crea el archivo SQLite y las tablas
            }

            return app;
        }
    }
}
