using SistemaVentasElectronica.Entities.DTOs;
using System;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Business.Services
{
    public interface IReporteService
    {
        // Reporte de ventas por período
        IEnumerable<ReporteVentasDTO> GetReporteVentas(DateTime desde, DateTime hasta);

        // Top productos más vendidos
        Dictionary<string, int> GetTopProductosMasVendidos(int top, DateTime desde, DateTime hasta);

        // Resumen para Dashboard
        DashboardResumenDTO GetResumenDashboard();
    }
}