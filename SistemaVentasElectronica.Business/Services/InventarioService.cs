using Dapper;
using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Business.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IProductoRepository _productoRepository;

        public InventarioService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public void ReponerStock(int idProducto, int cantidad, decimal precioCompra)
        {
            if (idProducto <= 0)
                throw new Exception("ID de producto inválido");

            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser positiva");

            if (precioCompra <= 0)
                throw new Exception("El precio de compra debe ser mayor a 0");

            var producto = _productoRepository.GetById(idProducto);
            if (producto == null)
                throw new Exception("El producto no existe");

            // Actualizar stock y precio de compra (promedio)
            using var conn = Data.Context.DatabaseConnection.Instance.GetConnection();
            string sql = @"UPDATE producto SET 
                           stock = stock + @Cantidad,
                           precio_compra = (@PrecioCompra + precio_compra) / 2
                           WHERE id_producto = @IdProducto";
            conn.Execute(sql, new { Cantidad = cantidad, PrecioCompra = precioCompra, IdProducto = idProducto });
        }

        public IEnumerable<Producto> GetProductosSinStock()
        {
            var todos = _productoRepository.GetAll();
            return todos.Where(p => p.Stock == 0);
        }

        public IEnumerable<Producto> GetProductosStockBajo()
        {
            return _productoRepository.GetLowStockProducts();
        }

        public decimal GetValorTotalInventario()
        {
            var productos = _productoRepository.GetAll();
            return productos.Sum(p => p.Stock * p.PrecioCompra);
        }

        public List<string> GenerarAlertasStock()
        {
            var alertas = new List<string>();
            var productosBajo = GetProductosStockBajo();
            var productosSinStock = GetProductosSinStock();

            foreach (var producto in productosSinStock)
            {
                alertas.Add($"⚠️ PRODUCTO AGOTADO: {producto.Nombre} - Stock: 0");
            }

            foreach (var producto in productosBajo.Where(p => p.Stock > 0))
            {
                alertas.Add($"📉 STOCK BAJO: {producto.Nombre} - Stock actual: {producto.Stock}, Mínimo: {producto.StockMinimo}");
            }

            return alertas;
        }
    }
}