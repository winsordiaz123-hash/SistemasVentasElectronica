using SistemaVentasElectronica.Data.Repositories;
using SistemaVentasElectronica.Entities.DTOs;
using SistemaVentasElectronica.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasElectronica.Business.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IClienteRepository _clienteRepository;

        public ReporteService(IVentaRepository ventaRepository, IProductoRepository productoRepository, IClienteRepository clienteRepository)
        {
            _ventaRepository = ventaRepository;
            _productoRepository = productoRepository;
            _clienteRepository = clienteRepository;
        }

        public IEnumerable<ReporteVentasDTO> GetReporteVentas(DateTime desde, DateTime hasta)
        {
            var ventas = _ventaRepository.GetVentasByDateRange(desde, hasta);
            var reporte = new List<ReporteVentasDTO>();

            foreach (var venta in ventas)
            {
                var ventaCompleta = _ventaRepository.GetById(venta.IdVenta);
                if (ventaCompleta?.Detalles != null)
                {
                    foreach (var detalle in ventaCompleta.Detalles)
                    {
                        var producto = _productoRepository.GetById(detalle.IdProducto);
                        var cliente = _clienteRepository.GetById(venta.IdCliente);

                        reporte.Add(new ReporteVentasDTO
                        {
                            Fecha = venta.Fecha,
                            Producto = producto?.Nombre ?? "Desconocido",
                            Cantidad = detalle.Cantidad,
                            Total = detalle.Subtotal,
                            Cliente = cliente != null ? $"{cliente.Nombre} {cliente.Apellido}" : "Cliente General"
                        });
                    }
                }
            }

            return reporte.OrderBy(r => r.Fecha);
        }

        public Dictionary<string, int> GetTopProductosMasVendidos(int top, DateTime desde, DateTime hasta)
        {
            var ventas = _ventaRepository.GetVentasByDateRange(desde, hasta);
            var productoVentas = new Dictionary<string, int>();

            foreach (var venta in ventas)
            {
                var ventaCompleta = _ventaRepository.GetById(venta.IdVenta);
                if (ventaCompleta?.Detalles != null)
                {
                    foreach (var detalle in ventaCompleta.Detalles)
                    {
                        var producto = _productoRepository.GetById(detalle.IdProducto);
                        string nombreProducto = producto?.Nombre ?? "Desconocido";

                        if (productoVentas.ContainsKey(nombreProducto))
                            productoVentas[nombreProducto] += detalle.Cantidad;
                        else
                            productoVentas[nombreProducto] = detalle.Cantidad;
                    }
                }
            }

            return productoVentas.OrderByDescending(x => x.Value).Take(top).ToDictionary(x => x.Key, x => x.Value);
        }

        public DashboardResumenDTO GetResumenDashboard()
        {
            var productos = _productoRepository.GetAll();
            var clientes = _clienteRepository.GetAll();
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var finMes = inicioMes.AddMonths(1).AddDays(-1);

            var ventasHoy = _ventaRepository.GetVentasDelDia();
            var ventasMes = _ventaRepository.GetVentasByDateRange(inicioMes, finMes);

            var productoMasVendido = GetProductoMasVendido(inicioMes, finMes);

            return new DashboardResumenDTO
            {
                TotalProductos = productos.Count(),
                TotalProductosStockBajo = productos.Count(p => p.Stock <= p.StockMinimo),
                TotalProductosSinStock = productos.Count(p => p.Stock == 0),
                TotalVentasHoy = ventasHoy.Sum(v => v.Total),
                TotalVentasMes = ventasMes.Sum(v => v.Total),
                TotalClientes = clientes.Count(),
                ProductoMasVendido = productoMasVendido?.Nombre ?? "Sin ventas"
            };
        }

        private Producto? GetProductoMasVendido(DateTime desde, DateTime hasta)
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

            var productoMasVendidoId = productoVentas.OrderByDescending(x => x.Value).First().Key;
            return _productoRepository.GetById(productoMasVendidoId);
        }
    }
}