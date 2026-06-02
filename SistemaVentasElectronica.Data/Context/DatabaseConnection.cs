#nullable disable
using Microsoft.Data.SqlClient;
// resto del código...

namespace SistemaVentasElectronica.Data.Context
{
    public class DatabaseConnection
    {
        private static DatabaseConnection? _instance;
        private static readonly object _lock = new object();
        private readonly string _connectionString;

        // Constructor privado (patrón Singleton)
        private DatabaseConnection()
        {
            // === IMPORTANTE: AJUSTA ESTA CADENA SEGÚN TU SQL SERVER ===

            // Opción 1: Autenticación de Windows (recomendado para desarrollo)
            _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=sistema_ventas_electronica;Integrated Security=True;";

            // Opción 2: Si usas SQL Server Express:
            // _connectionString = "Server=localhost\\SQLEXPRESS;Database=sistema_ventas_electronica;Integrated Security=True;";

            // Opción 3: Autenticación SQL (usuario y contraseña):
            // _connectionString = "Server=localhost;Database=sistema_ventas_electronica;User Id=tu_usuario;Password=tu_contraseña;";
        }

        // Propiedad pública para acceder a la única instancia
        public static DatabaseConnection Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DatabaseConnection();
                    return _instance;
                }
            }
        }

        // Método para obtener una conexión abierta
        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        // Método para probar la conexión
        public bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                return conn.State == System.Data.ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}