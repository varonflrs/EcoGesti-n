using System;

namespace EcologiaIntegral.Models
{
    public class Usuario
    {
        public string IdUsuario { get; set; } = string.Empty;
        public string Nombre { get; set; } = "S/N";
        public string Apellido { get; set; } = "S/A";
        public string Correo { get; set; } = "S/C";
        public string Telefono { get; set; } = "S/T";
        public string Rol { get; set; } = "Personal Operativo"; // 'Administrador' o 'Personal Operativo'
        public string Estado { get; set; } = "Activo"; // 'Activo' o 'Inactivo'
        public string ContrasenaHash { get; set; } = "S/P";
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Requerimiento
    {
        public string IdRequerimiento { get; set; } = string.Empty;
        public DateTime FechaRequerimiento { get; set; } = DateTime.Now;
        public string Titulo { get; set; } = "S/N";
        public string Descripcion { get; set; } = "S/D";
        public string Categoria { get; set; } = "Otros"; // 'Infraestructura', 'Mantenimiento', 'Limpieza', 'Cocina', 'Suministros', 'Otros'
        public string Prioridad { get; set; } = "Media"; // 'Alta', 'Media', 'Baja'
        public string Estado { get; set; } = "Pendiente"; // 'Pendiente', 'En Proceso', 'Resuelto', 'Cancelado'
        public DateTime FechaEstado { get; set; } = DateTime.Now;
        public string Ubicacion { get; set; } = "S/U";
        public string IdUsuario { get; set; } = string.Empty;
        
        // Propiedad extendida para mostrar el nombre del creador en la UI
        public string CreadorNombre { get; set; } = string.Empty;
    }

    public class Evidencia
    {
        public string IdEvidencia { get; set; } = string.Empty;
        public string IdRequerimiento { get; set; } = string.Empty;
        public string TipoEvidencia { get; set; } = "Foto"; // 'Foto' o 'Documento'
        public string RutaArchivo { get; set; } = "S/R";
        public string Descripcion { get; set; } = "S/D";
        public string MomentoEvidencia { get; set; } = "Inicial"; // 'Inicial' o 'Cierre'
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string IdUsuario { get; set; } = string.Empty;
        
        // Propiedades extendidas para mostrar datos descriptivos en la UI
        public string UsuarioNombre       { get; set; } = string.Empty;
        public string RequerimientoTitulo { get; set; } = string.Empty;
    }

    public class Seguimiento
    {
        public string IdSeguimiento { get; set; } = string.Empty;
        public string IdRequerimiento { get; set; } = string.Empty;
        public string IdUsuarioAsignado { get; set; } = string.Empty;
        public string EstadoAsignacion { get; set; } = "Asignado"; // 'Asignado', 'En Proceso', 'Resuelto', 'Cancelado'
        public string Observacion { get; set; } = "S/O";
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Propiedades extendidas para mostrar datos descriptivos en la UI
        public string AsignadoNombre { get; set; } = string.Empty;
        public string RequerimientoTitulo { get; set; } = string.Empty;
    }
}
