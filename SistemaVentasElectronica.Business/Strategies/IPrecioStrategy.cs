namespace SistemaVentasElectronica.Business.Strategies
{
    public interface IPrecioStrategy
    {
        decimal CalcularPrecioFinal(decimal precioBase);
    }
}