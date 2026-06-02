using Dapper;
using SistemaVentasElectronica.Data.Context;
using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Data.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        public IEnumerable<Cliente> GetAll()
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM cliente ORDER BY nombre, apellido";
            return conn.Query<Cliente>(sql);
        }

        public Cliente? GetById(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM cliente WHERE id_cliente = @Id";
            return conn.QueryFirstOrDefault<Cliente>(sql, new { Id = id });
        }

        public Cliente? GetByDocumento(string documento)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM cliente WHERE documento = @Documento";
            return conn.QueryFirstOrDefault<Cliente>(sql, new { Documento = documento });
        }

        public void Add(Cliente cliente)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"INSERT INTO cliente (nombre, apellido, documento, telefono, email, direccion)
                           VALUES (@Nombre, @Apellido, @Documento, @Telefono, @Email, @Direccion);
                           SELECT CAST(SCOPE_IDENTITY() AS INT)";
            cliente.IdCliente = conn.QuerySingle<int>(sql, cliente);
        }

        public void Update(Cliente cliente)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"UPDATE cliente SET 
                           nombre = @Nombre, 
                           apellido = @Apellido, 
                           documento = @Documento, 
                           telefono = @Telefono, 
                           email = @Email, 
                           direccion = @Direccion
                           WHERE id_cliente = @IdCliente";
            conn.Execute(sql, cliente);
        }

        public void Delete(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "DELETE FROM cliente WHERE id_cliente = @Id";
            conn.Execute(sql, new { Id = id });
        }

        public IEnumerable<Cliente> SearchByName(string nombre)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM cliente WHERE nombre LIKE @Nombre OR apellido LIKE @Nombre";
            return conn.Query<Cliente>(sql, new { Nombre = $"%{nombre}%" });
        }
    }
}