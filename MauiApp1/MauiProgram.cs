using Microsoft.Extensions.Logging;
using Aplicacion.CasoDeUso;
using MauiApp1.VistaModelos;
using Aplicacion.Interfaces;
using Infraestructura.Repositorio;
using Infraestructura.Data;
using Dominio.Entidad;
using MauiApp1.Vistas;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp() // Se quitó el async porque el método original no usa await directo en su flujo principal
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

            //Definir la configuracion de SQLite
            string nombreBaseDatos = "restaurante.db3";
            string rutaBaseDatos = Path.Combine(FileSystem.AppDataDirectory, nombreBaseDatos);

            //Registrar el contexto de la base de datos
            builder.Services.AddSingleton(new AppDbContext(rutaBaseDatos));

            //Registrar los repositorios
            builder.Services.AddSingleton<IRepository<Mesa>, RepositorioSQLite<Mesa>>();
#endif

            // Registrar Servicios de la aplicacion
            builder.Services.AddTransient<ObtenerMesasCU>();

            //Registrar casos de uso
            builder.Services.AddTransient<Aplicacion>

            //Registrar el ViewModel
            builder.Services.AddTransient<DemoMesasVM>();

            //Registrar la vista
            builder.Services.AddTransient<DemoBindingListaMesasV>();


            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                // SOLUCIÓN 1: Se cambió .ServiceProvider por .Services
                var dbContext = app.Services.GetRequiredService<AppDbContext>();

                Task.Run(async () =>
                {
                    try
                    {
                        await dbContext.IniciarTablasAsync();
                        System.Diagnostics.Debug.WriteLine("TABLAS INICIALIZADAS");

                        // iniciar los datos de prueba
                        await SeedData.InicializarDatos(dbContext);

                    }
                    catch (Exception ex)
                    {
                        // SOLUCIÓN 2: Se unió System.Diagnostics.Debug.WriteLine en una sola línea
                        System.Diagnostics.Debug.WriteLine($"ERROR INICIALIZANDO TABLAS: {ex.Message} ");
                    }

                }).Wait(); // Wait() aqui es seguro porque esta fuera del hilo UI
            }

            return app;
        }
    }
}