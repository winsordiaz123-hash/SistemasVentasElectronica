using System;

namespace SistemaVentasElectronica.Entities.DTOs
{
    public class VentaDTO
    {
        public int IdVenta { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }
}