namespace SistemaVentasElectronica.Business.Strategies
{
    public class PrecioCreditoStrategy : IPrecioStrategy
    {
        public decimal CalcularPrecioFinal(decimal precioBase)
        {
            return precioBase * 1.05m; // 5% de recargo
        }
    }
}