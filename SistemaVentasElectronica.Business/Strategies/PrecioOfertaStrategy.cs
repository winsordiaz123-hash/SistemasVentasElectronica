namespace SistemaVentasElectronica.Business.Strategies
{
    public class PrecioOfertaStrategy : IPrecioStrategy
    {
        public decimal CalcularPrecioFinal(decimal precioBase)
        {
            return precioBase * 0.90m;
        }
    }
}