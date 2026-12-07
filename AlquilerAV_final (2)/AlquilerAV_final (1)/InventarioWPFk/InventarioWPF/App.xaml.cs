using InventarioWPF.Data;
using InventarioWPF.Repositories;
using InventarioWPF.Services;
using InventarioWPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;

namespace InventarioWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost _host;
        public App()
        {
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                ContentRootPath = AppContext.BaseDirectory
            });
            builder.Services.AddDbContextFactory<AlquilerDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Alquiler")));

            builder.Services.AddSingleton<IEquipoRepository, EquipoRepository>();
            builder.Services.AddSingleton<IClienteRepository, ClienteRepository>();
            builder.Services.AddSingleton<IAlquilerRepository, AlquilerRepository>();

            builder.Services.AddSingleton<IEquipoService, EquipoService>();
            builder.Services.AddSingleton<IClienteService, ClienteService>();
            builder.Services.AddSingleton<IAlquilerService, AlquilerService>();
            builder.Services.AddSingleton<IDevolucionService, DevolucionService>();
            builder.Services.AddSingleton<IExcelService, ExcelService>();
            builder.Services.AddSingleton<IPdfService, PdfService>();
            builder.Services.AddSingleton<IArchivoDialogoService, ArchivoDialogoService>();

            builder.Services.AddTransient<InicioViewModel>();
            builder.Services.AddTransient<EquipoViewModel>();
            builder.Services.AddTransient<ClienteViewModel>();
            builder.Services.AddTransient<AlquilerViewModel>();
            builder.Services.AddTransient<DevolucionViewModel>();
            builder.Services.AddTransient<ConsultaViewModel>();
            builder.Services.AddTransient<ReporteViewModel>();
            builder.Services.AddTransient<MainWindowViewModel>();
            builder.Services.AddTransient<MainWindow>();
            _host = builder.Build();
        }

        private async void OnStartup(object sender, StartupEventArgs e)
        {
            await _host.StartAsync();

            // Crea la base con las migraciones y carga datos de prueba
            try
            {
                var factory = _host.Services.GetRequiredService<IDbContextFactory<AlquilerDbContext>>();
                await using var db = await factory.CreateDbContextAsync();
                await db.Database.MigrateAsync();
                await DatosPrueba.CargarAsync(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar a la base de datos.\n\n" +
                    "Para configurarla:\n" +
                    "1. Instale SQL Server Express LocalDB.\n" +
                    "2. En una terminal ejecute: sqllocaldb info (debe aparecer MSSQLLocalDB).\n" +
                    "3. Si usa otro servidor, cambie la cadena \"Alquiler\" en el archivo appsettings.json\n" +
                    "   que está en la carpeta del programa:\n   " + AppContext.BaseDirectory + "\n\n" +
                    "Detalle: " + ex.Message,
                    "Configurar base de datos", MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown();
                return;
            }

            var main = _host.Services
            .GetRequiredService<MainWindow>();
            main.Show();
        }

        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
    }

}
