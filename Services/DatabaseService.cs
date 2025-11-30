using Npgsql;
using System;
using System.Data;

public class DatabaseService
{
    // Cadena de conexión centralizada
    public const string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=diegoalejo726;Database=postgres";

    /// <summary>
    /// Ejecuta un INSERT en la base de datos
    /// </summary>
    public static void EjecutarInsert(string query, params (string, object)[] parametros)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Open();
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                foreach (var (nombre, valor) in parametros)
                    cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }
    }

    /// <summary>
    /// Verifica si existe un registro en la base de datos
    /// </summary>
    public static bool ExisteRegistro(string tabla, string condicion, params (string, object)[] parametros)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Open();
            string query = $"SELECT COUNT(*) FROM {tabla} WHERE {condicion}";
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                foreach (var (nombre, valor) in parametros)
                    cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }

    /// <summary>
    /// Ejecuta un INSERT dentro de una transacción existente
    /// </summary>
    public static void EjecutarInsertEnTransaccion(NpgsqlConnection conn, string query, params (string, object)[] parametros)
    {
        using (var cmd = new NpgsqlCommand(query, conn))
        {
            foreach (var (nombre, valor) in parametros)
                cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Obtiene una conexión abierta a la base de datos
    /// </summary>
    public static NpgsqlConnection ObtenerConexion()
    {
        var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
