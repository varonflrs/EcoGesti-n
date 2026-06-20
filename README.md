# Ecología Integral - Registro y Seguimiento de Necesidades

Este proyecto es una aplicación de escritorio nativa para Windows desarrollada con **WPF** y **Blazor Hybrid**.

---

## 🛠️ Tecnologías y Frameworks Utilizados

1. **Backend / Motor de Escritorio:** **WPF (Windows Presentation Foundation)** con **.NET 10.0-windows**.
2. **Interfaz de Usuario (Frontend):** **Blazor Hybrid (Razor Components)**. 
   - En lugar de usar XAML para las vistas, toda la interfaz está hecha con HTML y CSS moderno dentro de componentes Blazor.
   - Utiliza `Microsoft.AspNetCore.Components.WebView.Wpf` para renderizar el contenido web en la ventana nativa de Windows.
3. **Estilos:** **CSS Vanilla**.
4. **Base de Datos:** **PostgreSQL** mediante el driver nativo de C# `Npgsql`.
5. **Cifrado de Seguridad:** **BCrypt.Net-Next** para contraseñas de usuarios.

---

## 🎨 Guía para el Diseño y Estética (Para la Diseñadora)

Si vas a modificar la parte estética, colores, tipografía, bordes o animaciones de la aplicación, este es el mapa del proyecto:

### 1. Archivo de Estilos Globales
* 📍 Ruta: `EcologiaIntegral/wwwroot/app.css`
* Aquí están definidos los colores principales (variables CSS), fuentes, layouts globales (Flexbox/Grid), botones generales y sombras. Puedes modificar este archivo para cambiar la apariencia general de toda la aplicación de una sola vez.

### 2. Estructura HTML Base
* 📍 Ruta: `EcologiaIntegral/wwwroot/index.html`
* Es la plantilla HTML que carga la aplicación. Si necesitas agregar fuentes externas de Google Fonts o librerías de iconos (como FontAwesome, Bootstrap Icons, etc.), puedes enlazar los `<link>` en el `<head>` de este archivo.

### 3. Componentes y Vistas Individuales
Las pantallas individuales de la aplicación están escritas en archivos `.razor` que combinan HTML y lógica.
* 📍 Ruta de las páginas: `EcologiaIntegral/Components/Pages/`
  - `Login.razor`: Pantalla de inicio de sesión.
  - `Dashboard.razor`: Tablero principal con estadísticas.
  - `NuevoRequerimiento.razor`: Formulario para registrar una nueva necesidad (con validación de privacidad y adjunto de evidencias).
  - `Requerimientos.razor`: Lista histórica y filtros.
  - `Asignacion.razor`: Tarjetas para que el Admin asigne responsables.
  - `Usuarios.razor`: Panel de gestión e inhabilitación de usuarios.
  - `MainLayout.razor`: Contenedor principal de la app (barra lateral de navegación y área de contenido).

> 💡 **Nota de Estilo Scoped:** Si deseas que un estilo CSS solo afecte a una página específica y no a todo el sistema, puedes crear un archivo `.razor.css` al lado del archivo `.razor` (por ejemplo, `Login.razor.css`) o escribir los estilos directamente en `app.css` usando clases específicas.

---

## 🚀 Cómo Trabajar en el Proyecto

1. **Abrir el proyecto:** Abre Visual Studio 2022 (o posterior) y abre el archivo `EcologiaIntegral.csproj`.
2. **Ejecutar en desarrollo:** Presiona `F5` o el botón de Play en Visual Studio. Esto iniciará la ventana de la aplicación.
3. **Hot Reload:** Cuando cambies código HTML o CSS en los archivos `.razor` o `app.css`, puedes guardar y hacer clic en el rayo de **Hot Reload** en Visual Studio para ver los cambios estéticos reflejados al instante sin reiniciar el programa.
