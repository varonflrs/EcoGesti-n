using System.Windows;
using Microsoft.AspNetCore.Components.WebView.Wpf;

namespace EcologiaIntegral
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Registrar el componente Blazor raíz programáticamente
            // (evita el error MC3066 de XAML con tipos Razor generados)
            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(Components.App)
            });
        }
    }
}