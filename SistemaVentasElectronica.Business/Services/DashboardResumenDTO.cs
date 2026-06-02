namespace SistemaVentasElectronica.Business.Services
{
    public class DashboardResumenDTO
    {
        public int TotalProductos { get; set; }
        public int TotalProductosStockBajo { get; set; }
        public int TotalProductosSinStock { get; set; }
        public decimal TotalVentasHoy { get; set; }
        public decimal TotalVentasMes { get; set; }
        public int TotalClientes { get; set; }
        public string ProductoMasVendido { get; set; } = string.Empty;
    }
}