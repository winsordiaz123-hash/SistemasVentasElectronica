using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Data.Repositories
{
    public interface IVentaRepository
    {
        // Obtener todas las ventas
        IEnumerable<Venta> GetAll();

        // Obtener una venta por ID (con sus detalles)
        Venta? GetById(int id);

        // Registrar una venta completa (venta + detalles) - USAR TRANSACCIÓN
        void AddVentaConDetalles(Venta venta, List<VentaDetalle> detalles);

        // Obtener ventas por rango de fechas
        IEnumerable<Venta> GetVentasByDateRange(DateTime desde, DateTime hasta);

        // Obtener ventas de hoy
        IEnumerable<Venta> GetVentasDelDia();

        // Obtener total de ventas por día (para gráficos)
        Dictionary<DateTime, decimal> GetVentasPorDia(int dias);
    }
}