using Dapper;
using SistemaVentasElectronica.Data.Context;
using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Data.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        public IEnumerable<Producto> GetAll()
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"SELECT p.*, c.nombre AS NombreCategoria 
                           FROM producto p
                           INNER JOIN categoria c ON p.id_categoria = c.id_categoria
                           WHERE p.activo = 1
                           ORDER BY p.nombre";
            return conn.Query<Producto>(sql);
        }

        public Producto? GetById(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"SELECT p.*, c.nombre AS NombreCategoria 
                           FROM producto p
                           INNER JOIN categoria c ON p.id_categoria = c.id_categoria
                           WHERE p.id_producto = @Id AND p.activo = 1";
            return conn.QueryFirstOrDefault<Producto>(sql, new { Id = id });
        }

        public void Add(Producto producto)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"INSERT INTO producto (id_categoria, nombre, descripcion, stock, 
                           precio_compra, precio_venta, stock_minimo, activo)
                           VALUES (@IdCategoria, @Nombre, @Descripcion, @Stock, 
                                   @PrecioCompra, @PrecioVenta, @StockMinimo, @Activo);
                           SELECT CAST(SCOPE_IDENTITY() AS INT)";
            producto.IdProducto = conn.QuerySingle<int>(sql, producto);
        }

        public void Update(Producto producto)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"UPDATE producto SET 
                           id_categoria = @IdCategoria, 
                           nombre = @Nombre,
                           descripcion = @Descripcion, 
                           stock = @Stock, 
                           precio_compra = @PrecioCompra,
                           precio_venta = @PrecioVenta, 
                           stock_minimo = @StockMinimo, 
                           activo = @Activo
                           WHERE id_producto = @IdProducto";
            conn.Execute(sql, producto);
        }

        public void Delete(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "UPDATE producto SET activo = 0 WHERE id_producto = @Id";
            conn.Execute(sql, new { Id = id });
        }

        public void UpdateStock(int idProducto, int cantidad)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = "UPDATE producto SET stock = stock - @Cantidad WHERE id_producto = @IdProducto";
            conn.Execute(sql, new { IdProducto = idProducto, Cantidad = cantidad });
        }

        public IEnumerable<Producto> GetLowStockProducts()
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"SELECT p.*, c.nombre AS NombreCategoria 
                           FROM producto p
                           INNER JOIN categoria c ON p.id_categoria = c.id_categoria
                           WHERE p.stock <= p.stock_minimo AND p.activo = 1";
            return conn.Query<Producto>(sql);
        }

        public IEnumerable<Producto> SearchByName(string nombre)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string sql = @"SELECT p.*, c.nombre AS NombreCategoria 
                           FROM producto p
                           INNER JOIN categoria c ON p.id_categoria = c.id_categoria
                           WHERE p.nombre LIKE @Nombre AND p.activo = 1";
            return conn.Query<Producto>(sql, new { Nombre = $"%{nombre}%" });
        }
    }
}