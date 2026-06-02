#nullable disable
using Dapper;
using SistemaVentasElectronica.Business.Strategies;
using SistemaVentasElectronica.Data.Context;
using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace SistemaVentasElectronica.Business.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IProductoRepository _productoRepository;

        public VentaService(IVentaRepository ventaRepository, IProductoRepository productoRepository)
        {
            _ventaRepository = ventaRepository;
            _productoRepository = productoRepository;
        }

        public void RegistrarVenta(Venta venta, List<VentaDetalle> detalles, string metodoPago)
        {
            if (venta == null)
                throw new ArgumentNullException(nameof(venta), "La venta no puede ser nula");

            if (detalles == null || detalles.Count == 0)
                throw new Exception("La venta debe tener al menos un producto");

            if (venta.IdCliente <= 0)
                throw new Exception("Debe seleccionar un cliente");

            foreach (var detalle in detalles)
            {
                var producto = _productoRepository.GetById(detalle.IdProducto);
                if (producto == null)
                    throw new Exception($"El producto con ID {detalle.IdProducto} no existe");

                if (producto.Stock < detalle.Cantidad)
                    throw new Exception($"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, Solicitado: {detalle.Cantidad}");

                if (detalle.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a cero");
            }

            IPrecioStrategy strategy = metodoPago switch
            {
                "Contado" => new PrecioContadoStrategy(),
                "Credito" => new PrecioCreditoStrategy(),
                "Oferta" => new PrecioOfertaStrategy(),
                _ => new PrecioContadoStrategy()
            };

            decimal total = 0;
            foreach (var detalle in detalles)
            {
                var producto = _productoRepository.GetById(detalle.IdProducto);
                detalle.PrecioUnitario = strategy.CalcularPrecioFinal(producto.PrecioVenta);
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                total += detalle.Subtotal;
            }

            venta.Total = total;
            venta.MetodoPago = metodoPago;
            venta.Estado = "Completada";
            venta.Fecha = DateTime.Now;

            using (var scope = new TransactionScope())
            {
                _ventaRepository.AddVentaConDetalles(venta, detalles);

                foreach (var detalle in detalles)
                {
                    _productoRepository.UpdateStock(detalle.IdProducto, detalle.Cantidad);
                }

                scope.Complete();
            }
        }

        public IEnumerable<Venta> GetAll()
        {
            return _ventaRepository.GetAll();
        }

        public Venta GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID de venta inválido");

            return _ventaRepository.GetById(id);
        }

        public IEnumerable<Venta> GetVentasPorFecha(DateTime desde, DateTime hasta)
        {
            if (desde > hasta)
                throw new Exception("La fecha 'desde' no puede ser mayor a la fecha 'hasta'");

            return _ventaRepository.GetVentasByDateRange(desde, hasta);
        }

        public IEnumerable<Venta> GetVentasDelDia()
        {
            return _ventaRepository.GetVentasDelDia();
        }

        public decimal GetTotalVentasHoy()
        {
            var ventasHoy = GetVentasDelDia();
            decimal total = 0;
            foreach (var venta in ventasHoy)
                total += venta.Total;
            return total;
        }

        public decimal GetTotalVentasMes()
        {
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var finMes = inicioMes.AddMonths(1).AddDays(-1);
            var ventasMes = GetVentasPorFecha(inicioMes, finMes);
            decimal total = 0;
            foreach (var venta in ventasMes)
                total += venta.Total;
            return total;
        }

        public Producto GetProductoMasVendido(DateTime desde, DateTime hasta)
        {
            var ventas = _ventaRepository.GetVentasByDateRange(desde, hasta);
            var productoVentas = new Dictionary<int, int>();

            foreach (var venta in ventas)
            {
                var ventaCompleta = _ventaRepository.GetById(venta.IdVenta);
                if (ventaCompleta?.Detalles != null)
                {
                    foreach (var detalle in ventaCompleta.Detalles)
                    {
                        if (productoVentas.ContainsKey(detalle.IdProducto))
                            productoVentas[detalle.IdProducto] += detalle.Cantidad;
                        else
                            productoVentas[detalle.IdProducto] = detalle.Cantidad;
                    }
                }
            }

            if (productoVentas.Count == 0)
                return null;

            int productoMasVendidoId = 0;
            int maxCantidad = 0;
            foreach (var item in productoVentas)
            {
                if (item.Value > maxCantidad)
                {
                    maxCantidad = item.Value;
                    productoMasVendidoId = item.Key;
                }
            }

            return _productoRepository.GetById(productoMasVendidoId);
        }

        public void CancelarVenta(int idVenta)
        {
            if (idVenta <= 0)
                throw new Exception("ID de venta inválido");

            var venta = GetById(idVenta);
            if (venta == null)
                throw new Exception("La venta no existe");

            if (venta.Estado == "Cancelada")
                throw new Exception("La venta ya está cancelada");

            using (var scope = new TransactionScope())
            {
                if (venta.Detalles != null)
                {
                    foreach (var detalle in venta.Detalles)
                    {
                        using var conn = DatabaseConnection.Instance.GetConnection();
                        string sql = "UPDATE producto SET stock = stock + @Cantidad WHERE id_producto = @IdProducto";
                        conn.Execute(sql, new { Cantidad = detalle.Cantidad, IdProducto = detalle.IdProducto });
                    }
                }

                using var conn2 = DatabaseConnection.Instance.GetConnection();
                string sqlUpdate = "UPDATE venta SET estado = 'Cancelada' WHERE id_venta = @IdVenta";
                conn2.Execute(sqlUpdate, new { IdVenta = idVenta });

                scope.Complete();
            }
        }
    }
}