namespace SistemaVentasElectronica.Entities.Models
{
    public class VentaDetalle
    {
        public int IdDetalle { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        // Propiedad adicional (para mostrar en pantalla)
        public string NombreProducto { get; set; } = string.Empty;
    }
}