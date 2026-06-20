using System;
using System.IO;
using System.Threading.Tasks;
using Npgsql;
using Microsoft.Extensions.Configuration;

namespace EcologiaIntegral.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;
        private readonly string _adminConnectionString;

        public DatabaseInitializer(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("PostgresConnection")!;

            // Connection string a 'postgres' para crear la base si no existe
            var builder = new NpgsqlConnectionStringBuilder(_connectionString);
            string dbName = builder.Database!;
            builder.Database = "postgres";
            _adminConnectionString = builder.ConnectionString;
        }

        /// <summary>
        /// Punto de entrada principal: crea la base de datos, tablas y datos semilla si no existen.
        /// </summary>
        public async Task InitializeAsync()
        {
            await EnsureDatabaseExistsAsync();
            await EnsureSchemaAsync();
            await EnsureEvidenceFolderAsync();
        }

        private async Task EnsureDatabaseExistsAsync()
        {
            var targetDb = new NpgsqlConnectionStringBuilder(_connectionString).Database!;

            await using var adminConn = new NpgsqlConnection(_adminConnectionString);
            await adminConn.OpenAsync();

            await using var checkCmd = new NpgsqlCommand(
                $"SELECT 1 FROM pg_database WHERE datname = '{targetDb}'", adminConn);
            var exists = await checkCmd.ExecuteScalarAsync();

            if (exists == null)
            {
                await using var createCmd = new NpgsqlCommand(
                    $"CREATE DATABASE \"{targetDb}\" ENCODING 'UTF8'", adminConn);
                await createCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task EnsureSchemaAsync()
        {
            // Buscar schema.sql junto al ejecutable
            string schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", "schema.sql");
            if (!File.Exists(schemaPath)) return;

            string sql = await File.ReadAllTextAsync(schemaPath);

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            // Solo ejecutar si las tablas no existen aún
            await using var checkCmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'usuario'",
                conn);
            long tableCount = (long)(await checkCmd.ExecuteScalarAsync())!;

            if (tableCount == 0)
            {
                await using var schemaCmd = new NpgsqlCommand(sql, conn);
                await schemaCmd.ExecuteNonQueryAsync();
            }
        }

        private Task EnsureEvidenceFolderAsync()
        {
            try
            {
                // Leer la ruta desde appsettings.json si fuera accesible, por defecto una local
                string folder = Path.Combine("C:\\EcologiaIntegral", "Evidencias");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
            }
            catch { /* Si hay restricción de permisos no interrumpir el inicio */ }
            return Task.CompletedTask;
        }
    }
}
