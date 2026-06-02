using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Data.Repositories
{
    public interface IProductoRepository
    {
        // Obtener todos los productos activos
        IEnumerable<Producto> GetAll();

        // Obtener un producto por su ID
        Producto? GetById(int id);

        // Agregar un nuevo producto
        void Add(Producto producto);

        // Actualizar un producto existente
        void Update(Producto producto);

        // Eliminar (desactivar) un producto
        void Delete(int id);

        // Actualizar el stock de un producto (restar cantidad vendida)
        void UpdateStock(int idProducto, int cantidad);

        // Obtener productos con stock bajo (stock <= stock_minimo)
        IEnumerable<Producto> GetLowStockProducts();

        // Buscar productos por nombre
        IEnumerable<Producto> SearchByName(string nombre);
    }
}