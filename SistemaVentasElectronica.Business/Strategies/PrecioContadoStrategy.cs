namespace SistemaVentasElectronica.Business.Strategies
{
    public class PrecioContadoStrategy : IPrecioStrategy
    {
        public decimal CalcularPrecioFinal(decimal precioBase)
        {
            return precioBase; // Sin descuento ni recargo
        }
    }
}