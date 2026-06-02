using System;

namespace SistemaVentasElectronica.Entities.DTOs
{
    public class ReporteVentasDTO
    {
        public DateTime Fecha { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string Cliente { get; set; } = string.Empty;
    }
}