using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IVentaService
    {
        // Registrar una nueva venta (con validaciones y actualización de stock)
        void RegistrarVenta(Venta venta, List<VentaDetalle> detalles, string metodoPago);

        // Obtener todas las ventas
        IEnumerable<Venta> GetAll();

        // Obtener venta por ID (con detalles)
        Venta? GetById(int id);

        // Obtener ventas por rango de fechas
        IEnumerable<Venta> GetVentasPorFecha(DateTime desde, DateTime hasta);

        // Obtener ventas de hoy
        IEnumerable<Venta> GetVentasDelDia();

        // Obtener total de ventas de hoy
        decimal GetTotalVentasHoy();

        // Obtener total de ventas del mes
        decimal GetTotalVentasMes();

        // Obtener producto más vendido en un período
        Producto? GetProductoMasVendido(DateTime desde, DateTime hasta);

        // Cancelar una venta (revertir stock)
        void CancelarVenta(int idVenta);
    }
}