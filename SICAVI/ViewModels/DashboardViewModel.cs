using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SICAVI.DAL.Data;
using SICAVI.DAL.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SICAVI.WinUI.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly ConnectionContext _context;

        [ObservableProperty] private int totalProductos;
        [ObservableProperty] private int productosStockCritico;
        [ObservableProperty] private int productosSinStock;
        [ObservableProperty] private decimal valorInventario;
        [ObservableProperty] private int ventasHoy;
        [ObservableProperty] private decimal ingresosHoy;
        [ObservableProperty] private string ultimaActualizacion = string.Empty;

        public ObservableCollection<Producto> ProductosCriticos { get; } = new();
        public ObservableCollection<ResumenVentaDia> VentasUltimos7Dias { get; } = new();

        public DashboardViewModel()
        {
            _context = App.Services.GetRequiredService<ConnectionContext>();
            SeedVentasDemo();
            CargarDatos();
        }

        [RelayCommand]
        public void Refrescar() => CargarDatos();

        private void CargarDatos()
        {
            CargarKpisInventario();
            CargarKpisVentas();
            CargarProductosCriticos();
            CargarVentasSemanales();
            UltimaActualizacion = $"Actualizado: {DateTime.Now:HH:mm:ss}";
        }

        private void CargarKpisInventario()
        {
            var productos = _context.Productos.ToList();
            TotalProductos = productos.Count;
            ProductosStockCritico = productos.Count(p => p.Stock > 0 && p.Stock <= 5);
            ProductosSinStock = productos.Count(p => p.Stock == 0);
            ValorInventario = productos.Sum(p => p.Precio * p.Stock);
        }

        private void CargarKpisVentas()
        {
            try
            {
                var hoy = DateTime.Today;
                var ventasDeHoy = _context.Set<Venta>()
                    .Where(v => v.Fecha.Date == hoy)
                    .ToList();

                VentasHoy = ventasDeHoy.Count;
                IngresosHoy = ventasDeHoy.Sum(v => v.Total);
            }
            catch { VentasHoy = 0; IngresosHoy = 0; }
        }

        private void CargarProductosCriticos()
        {
            ProductosCriticos.Clear();
            var criticos = _context.Productos
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .Take(10)
                .ToList();

            foreach (var p in criticos)
                ProductosCriticos.Add(p);
        }

        private void CargarVentasSemanales()
        {
            VentasUltimos7Dias.Clear();
            try
            {
                var inicio = DateTime.Today.AddDays(-6);
                var fin = DateTime.Today.AddDays(1);

                var ventas = _context.Set<Venta>()
                    .Where(v => v.Fecha >= inicio && v.Fecha < fin)
                                    .ToList()
                    .GroupBy(v => v.Fecha.Date)
                    .Select(g => new ResumenVentaDia
                    {
                        Fecha = g.Key,
                        Cantidad = g.Count(),
                        Total = g.Sum(v => v.Total)
                    })
                    .OrderBy(r => r.Fecha)
                    .ToList();

                for (int i = 6; i >= 0; i--)
                {
                    var dia = DateTime.Today.AddDays(-i);
                    var existente = ventas.FirstOrDefault(v => v.Fecha == dia);
                    VentasUltimos7Dias.Add(existente ?? new ResumenVentaDia
                    {
                        Fecha = dia,
                        Cantidad = 0,
                        Total = 0
                    });
                }

                var max = VentasUltimos7Dias.Max(v => v.Cantidad);

                foreach (var item in VentasUltimos7Dias)
                {
                    item.Altura = max == 0 ? 4 : (item.Cantidad * 60.0 / max);
                }
            }
            catch
            {
                for (int i = 6; i >= 0; i--)
                    VentasUltimos7Dias.Add(new ResumenVentaDia
                    {
                        Fecha = DateTime.Today.AddDays(-i),
                        Cantidad = 0,
                        Total = 0
                    });
            }
        }

        private void SeedVentasDemo()
        {
            var hoy = DateTime.Today;
            var random = new Random();

            for (int i = 6; i >= 0; i--)
            {
                var fecha = hoy.AddDays(-i);

                bool existe = _context.Ventas
                    .Any(v => v.Fecha >= fecha && v.Fecha < fecha.AddDays(1));

                if (existe) continue;

                int cantidadVentas = random.Next(2, 6);

                for (int j = 0; j < cantidadVentas; j++)
                {
                    _context.Ventas.Add(new Venta
                    {
                        Fecha = fecha.AddMinutes(random.Next(0, 1440)),
                        Total = random.Next(10000, 100000)
                    });
                }
            }

            _context.SaveChanges();
        }
    }

    public class ResumenVentaDia
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
        public double Altura { get; set; }
        public decimal Total { get; set; }
        public string DiaCorto => Fecha.ToString("ddd dd");
    }
}