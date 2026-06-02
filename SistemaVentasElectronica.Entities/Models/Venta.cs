using System;
using System.Collections.Generic;

namespace SistemaVentasElectronica.Entities.Models
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public string MetodoPago { get; set; } = "Efectivo";
        public string Estado { get; set; } = "Completada";

        // Propiedades adicionales (para mostrar en reportes)
        public string NombreCliente { get; set; } = string.Empty;

        // Relación: una venta tiene muchos detalles
        public List<VentaDetalle> Detalles { get; set; } = new List<VentaDetalle>();
    }
}