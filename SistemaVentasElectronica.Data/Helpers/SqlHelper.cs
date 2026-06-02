using Dapper;
using SistemaVentasElectronica.Data.Context;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SistemaVentasElectronica.Data.Helpers
{
    public static class SqlHelper
    {
        /// <summary>
        /// Ejecuta una consulta SQL que devuelve una lista de objetos
        /// </summary>
        public static IEnumerable<T> ExecuteQuery<T>(string sql, object? parameters = null)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            return conn.Query<T>(sql, parameters);
        }

        /// <summary>
        /// Ejecuta una consulta SQL que devuelve un solo objeto
        /// </summary>
        public static T? ExecuteQueryFirst<T>(string sql, object? parameters = null)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            return conn.QueryFirstOrDefault<T>(sql, parameters);
        }

        /// <summary>
        /// Ejecuta un comando SQL (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteCommand(string sql, object? parameters = null)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            return conn.Execute(sql, parameters);
        }

        /// <summary>
        /// Ejecuta un comando SQL y devuelve el ID generado (SCOPE_IDENTITY)
        /// </summary>
        public static T ExecuteScalar<T>(string sql, object? parameters = null)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            return conn.ExecuteScalar<T>(sql, parameters);
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        public static bool TestConnection()
        {
            return DatabaseConnection.Instance.TestConnection();
        }
    }
}