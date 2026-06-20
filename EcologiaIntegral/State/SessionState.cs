using EcologiaIntegral.Models;

namespace EcologiaIntegral.State
{
    /// <summary>
    /// Mantiene el estado de sesión del usuario actual en memoria durante la ejecución del programa.
    /// Se registra como Singleton en el DI container para que sea accesible desde todos los componentes Blazor.
    /// </summary>
    public class SessionState
    {
        public Usuario? UsuarioActual { get; private set; }
        public bool IsAuthenticated => UsuarioActual != null;
        public bool IsAdmin => UsuarioActual?.Rol == "Administrador";

        public event Action? OnChange;

        public void Login(Usuario usuario)
        {
            UsuarioActual = usuario;
            NotifyStateChanged();
        }

        public void Logout()
        {
            UsuarioActual = null;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
