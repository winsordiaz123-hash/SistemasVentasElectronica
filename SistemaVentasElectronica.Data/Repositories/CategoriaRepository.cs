using Dapper;
using SistemaVentasElectronica.Data.Context;
using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Data.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        public IEnumerable<Categoria> GetAll()
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM categoria ORDER BY nombre";
            return conn.Query<Categoria>(sql);
        }

        public Categoria? GetById(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "SELECT * FROM categoria WHERE id_categoria = @Id";
            return conn.QueryFirstOrDefault<Categoria>(sql, new { Id = id });
        }
    }
}