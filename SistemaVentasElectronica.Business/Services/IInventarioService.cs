using SistemaVentasElectronica.Entities.Models;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IInventarioService
    {
        // Reponer stock de un producto (compra a proveedor)
        void ReponerStock(int idProducto, int cantidad, decimal precioCompra);

        // Obtener productos con stock crítico (stock = 0)
        IEnumerable<Producto> GetProductosSinStock();

        // Obtener productos con stock bajo (stock <= stock_minimo)
        IEnumerable<Producto> GetProductosStockBajo();

        // Obtener valor total del inventario
        decimal GetValorTotalInventario();

        // Generar alerta de stock bajo (para mostrar en Dashboard)
        List<string> GenerarAlertasStock();
    }
}