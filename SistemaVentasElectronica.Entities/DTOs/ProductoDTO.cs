namespace SistemaVentasElectronica.Entities.DTOs
{
    public class ProductoDTO
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal PrecioVenta { get; set; }
        public string Estado => Stock <= 5 ? "Stock Bajo" : "Normal";
    }
}