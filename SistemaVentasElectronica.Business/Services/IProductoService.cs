using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IProductoService
    {
        // Obtener todos los productos
        IEnumerable<Producto> GetAll();

        // Obtener producto por ID
        Producto? GetById(int id);

        // Agregar nuevo producto (con validaciones)
        void Add(Producto producto);

        // Actualizar producto existente
        void Update(Producto producto);

        // Eliminar (desactivar) producto
        void Delete(int id);

        // Actualizar stock después de una venta o reposición
        void ActualizarStock(int idProducto, int cantidad);

        // Obtener productos con stock bajo
        IEnumerable<Producto> GetLowStockProducts();

        // Buscar productos por nombre
        IEnumerable<Producto> SearchByName(string nombre);

        // Verificar si hay stock suficiente
        bool HayStockSuficiente(int idProducto, int cantidadRequerida);
    }
}