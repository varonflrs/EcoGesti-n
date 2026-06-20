using System;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EcologiaIntegral.Data;
using EcologiaIntegral.State;

namespace EcologiaIntegral
{
    public partial class App : Application
    {
        private IServiceProvider? _serviceProvider;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ── 1. Cargar configuración desde appsettings.json ──────────
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // ── 2. Registrar servicios en el contenedor DI ──────────────
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(config);
            services.AddSingleton<DatabaseInitializer>();
            services.AddSingleton<DatabaseService>();
            services.AddSingleton<SessionState>();

            // Registrar Blazor Hybrid
            services.AddWpfBlazorWebView();

#if DEBUG
            services.AddBlazorWebViewDeveloperTools();
#endif

            _serviceProvider = services.BuildServiceProvider();

            // Publicar el IServiceProvider como recurso WPF (requerido por BlazorWebView)
            Resources.Add("Services", _serviceProvider);

            // ── 3. Inicializar base de datos automáticamente ─────────────
            try
            {
                var dbInit = _serviceProvider.GetRequiredService<DatabaseInitializer>();
                await dbInit.InitializeAsync();
            }
            catch (Exception ex)
            {
                var resultado = MessageBox.Show(
                    $"No se pudo conectar a PostgreSQL.\n\n" +
                    $"Verifique que:\n" +
                    $"  1. PostgreSQL está instalado y corriendo.\n" +
                    $"  2. Las credenciales en 'appsettings.json' son correctas.\n\n" +
                    $"Detalle del error:\n{ex.Message}\n\n" +
                    $"¿Desea continuar de todas formas? (Sin base de datos algunas funciones no funcionarán)",
                    "Error de Conexión — Ecología Integral",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (resultado == MessageBoxResult.No)
                {
                    Shutdown();
                    return;
                }
            }

            // ── 4. Abrir la ventana principal ────────────────────────────
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
