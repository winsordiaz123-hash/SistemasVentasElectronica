using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Business.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public IEnumerable<Producto> GetAll()
        {
            return _productoRepository.GetAll();
        }

        public Producto? GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto no es válido");

            return _productoRepository.GetById(id);
        }

        public void Add(Producto producto)
        {
            // Validaciones de negocio
            if (producto == null)
                throw new ArgumentNullException(nameof(producto), "El producto no puede ser nulo");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new Exception("El nombre del producto es obligatorio");

            if (producto.Nombre.Length < 3)
                throw new Exception("El nombre del producto debe tener al menos 3 caracteres");

            if (producto.PrecioVenta <= 0)
                throw new Exception("El precio de venta debe ser mayor a 0");

            if (producto.PrecioCompra <= 0)
                throw new Exception("El precio de compra debe ser mayor a 0");

            if (producto.PrecioCompra >= producto.PrecioVenta)
                throw new Exception("El precio de venta debe ser mayor al precio de compra");

            if (producto.Stock < 0)
                throw new Exception("El stock no puede ser negativo");

            if (producto.StockMinimo < 0)
                throw new Exception("El stock mínimo no puede ser negativo");

            if (producto.IdCategoria <= 0)
                throw new Exception("Debe seleccionar una categoría");

            // Si pasa todas las validaciones, se guarda
            _productoRepository.Add(producto);
        }

        public void Update(Producto producto)
        {
            if (producto == null)
                throw new ArgumentNullException(nameof(producto));

            if (producto.IdProducto <= 0)
                throw new Exception("ID de producto inválido");

            var productoExistente = _productoRepository.GetById(producto.IdProducto);
            if (productoExistente == null)
                throw new Exception("El producto no existe");

            // Validaciones similares a Add
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new Exception("El nombre del producto es obligatorio");

            if (producto.PrecioVenta <= 0)
                throw new Exception("El precio de venta debe ser mayor a 0");

            if (producto.Stock < 0)
                throw new Exception("El stock no puede ser negativo");

            _productoRepository.Update(producto);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("ID de producto inválido");

            var producto = _productoRepository.GetById(id);
            if (producto == null)
                throw new Exception("El producto no existe");

            _productoRepository.Delete(id);
        }

        public void ActualizarStock(int idProducto, int cantidad)
        {
            if (idProducto <= 0)
                throw new Exception("ID de producto inválido");

            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser positiva");

            var producto = _productoRepository.GetById(idProducto);
            if (producto == null)
                throw new Exception("El producto no existe");

            if (producto.Stock < cantidad)
                throw new Exception($"Stock insuficiente. Stock actual: {producto.Stock}, Requerido: {cantidad}");

            _productoRepository.UpdateStock(idProducto, cantidad);
        }

        public IEnumerable<Producto> GetLowStockProducts()
        {
            return _productoRepository.GetLowStockProducts();
        }

        public IEnumerable<Producto> SearchByName(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return GetAll();

            return _productoRepository.SearchByName(nombre);
        }

        public bool HayStockSuficiente(int idProducto, int cantidadRequerida)
        {
            var producto = GetById(idProducto);
            if (producto == null)
                return false;

            return producto.Stock >= cantidadRequerida;
        }
    }
}