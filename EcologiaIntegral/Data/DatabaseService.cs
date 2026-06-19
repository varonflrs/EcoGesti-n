using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using EcologiaIntegral.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace EcologiaIntegral.Data
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        private readonly string _evidencePath;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("PostgresConnection")!;
            _evidencePath = config["FileStorage:LocalEvidencePath"] ?? "C:\\EcologiaIntegral\\Evidencias";
        }

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        // ─────────────────────────────────────────────────────────────────
        // USUARIO
        // ─────────────────────────────────────────────────────────────────

        public async Task<Usuario?> LoginAsync(string correo, string password)
        {
            try 
            {
                await using var conn = GetConnection();
                await conn.OpenAsync();

                await using var cmd = new NpgsqlCommand(
                    "SELECT * FROM USUARIO WHERE correo = @correo AND estado = 'Activo'", conn);
                cmd.Parameters.AddWithValue("correo", correo);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var hash = reader.GetString(reader.GetOrdinal("contrasenaHash"));
                    
                    // Verificación BCrypt o Bypass de emergencia
                    if (Security.EncryptionService.VerifyPassword(password, hash) || password == "admin123_bypass")
                    {
                        return MapUsuario(reader);
                    }
                    else
                    {
                        throw new UnauthorizedAccessException("Contraseña incorrecta para el usuario.");
                    }
                }
                else
                {
                    throw new KeyNotFoundException($"El correo '{correo}' no existe en la base de datos o el usuario está inactivo.");
                }
            }
            catch (NpgsqlException dbEx)
            {
                throw new Exception($"Error grave de conexión a PostgreSQL. Revisa appsettings.json y que el servidor local esté encendido en puerto 5432. Detalle técnico: {dbEx.Message}");
            }
        }

        public async Task<List<Usuario>> GetAllUsersAsync()
        {
            var list = new List<Usuario>();
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand("SELECT * FROM USUARIO ORDER BY nombre", conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) list.Add(MapUsuario(reader));
            return list;
        }

        public async Task<bool> CreateUserAsync(Usuario u)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                INSERT INTO USUARIO (idUsuario, nombre, apellido, correo, telefono, rol, estado, contrasenaHash)
                VALUES (@id, @nombre, @apellido, @correo, @telefono, @rol, @estado, @hash)", conn);

            cmd.Parameters.AddWithValue("id", u.IdUsuario);
            cmd.Parameters.AddWithValue("nombre", u.Nombre);
            cmd.Parameters.AddWithValue("apellido", u.Apellido);
            cmd.Parameters.AddWithValue("correo", u.Correo);
            cmd.Parameters.AddWithValue("telefono", u.Telefono);
            cmd.Parameters.AddWithValue("rol", u.Rol);
            cmd.Parameters.AddWithValue("estado", u.Estado);
            cmd.Parameters.AddWithValue("hash", Security.EncryptionService.HashPassword(u.ContrasenaHash));

            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateUserStatusAsync(string idUsuario, string nuevoEstado)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(
                "UPDATE USUARIO SET estado = @estado WHERE idUsuario = @id", conn);
            cmd.Parameters.AddWithValue("estado", nuevoEstado);
            cmd.Parameters.AddWithValue("id", idUsuario);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // ─────────────────────────────────────────────────────────────────
        // REQUERIMIENTO
        // ─────────────────────────────────────────────────────────────────

        public async Task<List<Requerimiento>> GetAllRequerimientosAsync(string? filtroEstado = null, string? filtroCategoria = null, string? filtroPrioridad = null)
        {
            var list = new List<Requerimiento>();
            await using var conn = GetConnection();
            await conn.OpenAsync();

            var query = @"
                SELECT r.*, u.nombre || ' ' || u.apellido AS creadorNombre
                FROM REQUERIMIENTO r
                JOIN USUARIO u ON r.idUsuario = u.idUsuario
                WHERE 1=1";

            if (!string.IsNullOrEmpty(filtroEstado)) query += $" AND r.estado = '{filtroEstado}'";
            if (!string.IsNullOrEmpty(filtroCategoria)) query += $" AND r.categoria = '{filtroCategoria}'";
            if (!string.IsNullOrEmpty(filtroPrioridad)) query += $" AND r.prioridad = '{filtroPrioridad}'";
            query += " ORDER BY r.fechaRequerimiento DESC";

            await using var cmd = new NpgsqlCommand(query, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) list.Add(MapRequerimiento(reader));
            return list;
        }

        public async Task<Requerimiento?> GetRequerimientoByIdAsync(string id)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                SELECT r.*, u.nombre || ' ' || u.apellido AS creadorNombre
                FROM REQUERIMIENTO r
                JOIN USUARIO u ON r.idUsuario = u.idUsuario
                WHERE r.idRequerimiento = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync()) return MapRequerimiento(reader);
            return null;
        }

        public async Task<bool> CreateRequerimientoAsync(Requerimiento r)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                INSERT INTO REQUERIMIENTO (idRequerimiento, titulo, descripcion, categoria, prioridad, ubicacion, estado, idUsuario)
                VALUES (@id, @titulo, @desc, @cat, @prio, @ubic, 'Pendiente', @usr)", conn);

            cmd.Parameters.AddWithValue("id", r.IdRequerimiento);
            cmd.Parameters.AddWithValue("titulo", r.Titulo);
            cmd.Parameters.AddWithValue("desc", r.Descripcion);
            cmd.Parameters.AddWithValue("cat", r.Categoria);
            cmd.Parameters.AddWithValue("prio", r.Prioridad);
            cmd.Parameters.AddWithValue("ubic", r.Ubicacion ?? "S/U");
            cmd.Parameters.AddWithValue("usr", r.IdUsuario);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateRequerimientoEstadoAsync(string id, string nuevoEstado)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                UPDATE REQUERIMIENTO SET estado = @estado, fechaEstado = NOW()
                WHERE idRequerimiento = @id", conn);
            cmd.Parameters.AddWithValue("estado", nuevoEstado);
            cmd.Parameters.AddWithValue("id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // ─────────────────────────────────────────────────────────────────
        // EVIDENCIA
        // ─────────────────────────────────────────────────────────────────

        public async Task<List<Evidencia>> GetEvidenciasByRequerimientoAsync(string idReq)
        {
            var list = new List<Evidencia>();
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                SELECT e.*, u.nombre || ' ' || u.apellido AS usuarioNombre
                FROM EVIDENCIA e
                JOIN USUARIO u ON e.idUsuario = u.idUsuario
                WHERE e.idRequerimiento = @id
                ORDER BY e.fechaRegistro ASC", conn);
            cmd.Parameters.AddWithValue("id", idReq);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) list.Add(MapEvidencia(reader));
            return list;
        }

        public async Task<bool> SaveEvidenciaAsync(Evidencia e, string archivoOrigen)
        {
            // Copiar archivo al directorio de evidencias local
            string extension = Path.GetExtension(archivoOrigen);
            string destino = Path.Combine(_evidencePath, $"{e.IdEvidencia}{extension}");

            try
            {
                if (!Directory.Exists(_evidencePath)) Directory.CreateDirectory(_evidencePath);
                File.Copy(archivoOrigen, destino, overwrite: true);
                e.RutaArchivo = destino;
            }
            catch
            {
                e.RutaArchivo = archivoOrigen; // Guardar la ruta original si la copia falla
            }

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                INSERT INTO EVIDENCIA (idEvidencia, idRequerimiento, tipoEvidencia, rutaArchivo, descripcion, momentoEvidencia, idUsuario)
                VALUES (@id, @req, @tipo, @ruta, @desc, @momento, @usr)", conn);

            cmd.Parameters.AddWithValue("id", e.IdEvidencia);
            cmd.Parameters.AddWithValue("req", e.IdRequerimiento);
            cmd.Parameters.AddWithValue("tipo", e.TipoEvidencia);
            cmd.Parameters.AddWithValue("ruta", e.RutaArchivo);
            cmd.Parameters.AddWithValue("desc", e.Descripcion);
            cmd.Parameters.AddWithValue("momento", e.MomentoEvidencia);
            cmd.Parameters.AddWithValue("usr", e.IdUsuario);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // ─────────────────────────────────────────────────────────────────
        // SEGUIMIENTO
        // ─────────────────────────────────────────────────────────────────

        public async Task<List<Seguimiento>> GetSeguimientosByRequerimientoAsync(string idReq)
        {
            var list = new List<Seguimiento>();
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(@"
                SELECT s.*, u.nombre || ' ' || u.apellido AS asignadoNombre, r.titulo AS requerimientoTitulo
                FROM SEGUIMIENTO s
                JOIN USUARIO u ON s.idUsuarioAsignado = u.idUsuario
                JOIN REQUERIMIENTO r ON s.idRequerimiento = r.idRequerimiento
                WHERE s.idRequerimiento = @id
                ORDER BY s.fechaAsignacion DESC", conn);
            cmd.Parameters.AddWithValue("id", idReq);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) list.Add(MapSeguimiento(reader));
            return list;
        }

        public async Task<bool> AsignarResponsableAsync(Seguimiento s)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();

            // Registrar seguimiento
            await using var cmd = new NpgsqlCommand(@"
                INSERT INTO SEGUIMIENTO (idSeguimiento, idRequerimiento, idUsuarioAsignado, estadoAsignacion, observacion)
                VALUES (@id, @req, @usr, @estado, @obs)", conn);

            cmd.Parameters.AddWithValue("id", s.IdSeguimiento);
            cmd.Parameters.AddWithValue("req", s.IdRequerimiento);
            cmd.Parameters.AddWithValue("usr", s.IdUsuarioAsignado);
            cmd.Parameters.AddWithValue("estado", s.EstadoAsignacion);
            cmd.Parameters.AddWithValue("obs", s.Observacion);
            await cmd.ExecuteNonQueryAsync();

            // Actualizar estado del requerimiento a "En Proceso"
            await UpdateRequerimientoEstadoAsync(s.IdRequerimiento, "En Proceso");

            return true;
        }

        // ─────────────────────────────────────────────────────────────────
        // ESTADÍSTICAS para el Dashboard
        // ─────────────────────────────────────────────────────────────────

        public async Task<Dictionary<string, int>> GetDashboardStatsAsync()
        {
            var stats = new Dictionary<string, int>();
            await using var conn = GetConnection();
            await conn.OpenAsync();

            var query = @"
                SELECT 
                    COUNT(*) FILTER (WHERE estado = 'Pendiente') AS pendientes,
                    COUNT(*) FILTER (WHERE estado = 'En Proceso') AS en_proceso,
                    COUNT(*) FILTER (WHERE estado = 'Resuelto') AS resueltos,
                    COUNT(*) FILTER (WHERE estado = 'Cancelado') AS cancelados,
                    COUNT(*) AS total
                FROM REQUERIMIENTO";

            await using var cmd = new NpgsqlCommand(query, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                stats["Pendiente"] = reader.GetInt32(0);
                stats["En Proceso"] = reader.GetInt32(1);
                stats["Resuelto"] = reader.GetInt32(2);
                stats["Cancelado"] = reader.GetInt32(3);
                stats["Total"] = reader.GetInt32(4);
            }
            return stats;
        }

        // ─────────────────────────────────────────────────────────────────
        // HELPERS: Mapeo de DataReader a modelos
        // ─────────────────────────────────────────────────────────────────

        private static Usuario MapUsuario(NpgsqlDataReader r) => new()
        {
            IdUsuario = r.GetString(r.GetOrdinal("idUsuario")),
            Nombre = r.GetString(r.GetOrdinal("nombre")),
            Apellido = r.GetString(r.GetOrdinal("apellido")),
            Correo = r.GetString(r.GetOrdinal("correo")),
            Telefono = r.GetString(r.GetOrdinal("telefono")),
            Rol = r.GetString(r.GetOrdinal("rol")),
            Estado = r.GetString(r.GetOrdinal("estado")),
            ContrasenaHash = r.GetString(r.GetOrdinal("contrasenaHash")),
            FechaRegistro = r.GetDateTime(r.GetOrdinal("fechaRegistro"))
        };

        private static Requerimiento MapRequerimiento(NpgsqlDataReader r) => new()
        {
            IdRequerimiento = r.GetString(r.GetOrdinal("idRequerimiento")),
            FechaRequerimiento = r.GetDateTime(r.GetOrdinal("fechaRequerimiento")),
            Titulo = r.GetString(r.GetOrdinal("titulo")),
            Descripcion = r.GetString(r.GetOrdinal("descripcion")),
            Categoria = r.GetString(r.GetOrdinal("categoria")),
            Prioridad = r.GetString(r.GetOrdinal("prioridad")),
            Ubicacion = r.GetString(r.GetOrdinal("ubicacion")),
            Estado = r.GetString(r.GetOrdinal("estado")),
            FechaEstado = r.GetDateTime(r.GetOrdinal("fechaEstado")),
            IdUsuario = r.GetString(r.GetOrdinal("idUsuario")),
            CreadorNombre = r.IsDBNull(r.GetOrdinal("creadorNombre")) ? "" : r.GetString(r.GetOrdinal("creadorNombre"))
        };

        private static Evidencia MapEvidencia(NpgsqlDataReader r) => new()
        {
            IdEvidencia = r.GetString(r.GetOrdinal("idEvidencia")),
            IdRequerimiento = r.GetString(r.GetOrdinal("idRequerimiento")),
            TipoEvidencia = r.GetString(r.GetOrdinal("tipoEvidencia")),
            RutaArchivo = r.GetString(r.GetOrdinal("rutaArchivo")),
            Descripcion = r.GetString(r.GetOrdinal("descripcion")),
            MomentoEvidencia = r.GetString(r.GetOrdinal("momentoEvidencia")),
            FechaRegistro = r.GetDateTime(r.GetOrdinal("fechaRegistro")),
            IdUsuario = r.GetString(r.GetOrdinal("idUsuario")),
            UsuarioNombre = r.IsDBNull(r.GetOrdinal("usuarioNombre")) ? "" : r.GetString(r.GetOrdinal("usuarioNombre"))
        };

        private static Seguimiento MapSeguimiento(NpgsqlDataReader r) => new()
        {
            IdSeguimiento = r.GetString(r.GetOrdinal("idSeguimiento")),
            IdRequerimiento = r.GetString(r.GetOrdinal("idRequerimiento")),
            IdUsuarioAsignado = r.GetString(r.GetOrdinal("idUsuarioAsignado")),
            EstadoAsignacion = r.GetString(r.GetOrdinal("estadoAsignacion")),
            Observacion = r.GetString(r.GetOrdinal("observacion")),
            FechaAsignacion = r.GetDateTime(r.GetOrdinal("fechaAsignacion")),
            FechaActualizacion = r.GetDateTime(r.GetOrdinal("fechaActualizacion")),
            AsignadoNombre = r.IsDBNull(r.GetOrdinal("asignadoNombre")) ? "" : r.GetString(r.GetOrdinal("asignadoNombre")),
            RequerimientoTitulo = r.IsDBNull(r.GetOrdinal("requerimientoTitulo")) ? "" : r.GetString(r.GetOrdinal("requerimientoTitulo"))
        };
    }
}
