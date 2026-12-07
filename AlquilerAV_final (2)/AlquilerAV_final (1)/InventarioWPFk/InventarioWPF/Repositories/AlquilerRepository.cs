using InventarioWPF.Data;
using InventarioWPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public class AlquilerRepository : IAlquilerRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public AlquilerRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Alquiler> GuardarConStockAsync(Alquiler alquiler)
        {
            await using var db = await _factory.CreateDbContextAsync();
            await using var tx = await db.Database.BeginTransactionAsync();

            // Se toma en cuenta que el alquiler ya tiene sus detalles y que cada detalle tiene su equipo y cantidad
            foreach (var det in alquiler.Detalles)
            {
                var equipo = await db.Equipos.FindAsync(det.EquipoId);
                if (equipo is null)
                    throw new InvalidOperationException("Uno de los equipos no existe.");

                if (equipo.CantidadDisponible < det.Cantidad)
                    throw new InvalidOperationException(
                        $"No hay suficientes unidades de {equipo.Codigo}. Disponibles: {equipo.CantidadDisponible}, solicitadas: {det.Cantidad}.");

                equipo.CantidadDisponible -= det.Cantidad;
            }

            // Guardar el alquiler y sus detalles
            db.Alquileres.Add(alquiler);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return alquiler;
        }

        public async Task<Devolucion> GuardarDevolucionAsync(Devolucion devolucion)
        {
            await using var db = await _factory.CreateDbContextAsync();
            await using var tx = await db.Database.BeginTransactionAsync();

            var alquiler = await db.Alquileres
                .Include(a => a.Detalles)
                .FirstOrDefaultAsync(a => a.Id == devolucion.AlquilerId);
            if (alquiler is null)
                throw new InvalidOperationException("El alquiler no existe.");

            foreach (var dd in devolucion.Detalles)
            {
                var detalle = alquiler.Detalles.FirstOrDefault(d => d.Id == dd.AlquilerDetalleId);
                if (detalle is null)
                    throw new InvalidOperationException("La línea no pertenece al alquiler.");

                int pendiente = detalle.Cantidad - detalle.CantidadDevuelta;
                if (dd.Cantidad > pendiente)
                    throw new InvalidOperationException($"Solo quedan {pendiente} unidades pendientes.");

                detalle.CantidadDevuelta += dd.Cantidad;

                // El stock aumenta solo con las unidades devueltas
                var equipo = await db.Equipos.FindAsync(detalle.EquipoId);
                equipo!.CantidadDisponible += dd.Cantidad;
            }

            alquiler.TotalRecargos += devolucion.TotalRecargo;
            if (alquiler.Detalles.All(d => d.CantidadDevuelta == d.Cantidad))
                alquiler.Estado = EstadoAlquiler.Cerrado;

            db.Devoluciones.Add(devolucion);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return devolucion;
        }

        public async Task<List<Alquiler>> ObtenerTodosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Alquileres.AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles).ThenInclude(d => d.Equipo)
                .OrderByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<Alquiler?> ObtenerPorIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Alquileres.AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles).ThenInclude(d => d.Equipo)
                .Include(a => a.Devoluciones).ThenInclude(v => v.Detalles)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Alquiler>> ObtenerPorClienteAsync(int clienteId)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Alquileres.AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles).ThenInclude(d => d.Equipo)
                .Where(a => a.ClienteId == clienteId)
                .OrderByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<List<Alquiler>> ObtenerPorFechasAsync(DateTime desde, DateTime hasta)
        {
            var inicio = desde.Date;
            var fin = hasta.Date;
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Alquileres.AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles).ThenInclude(d => d.Equipo)
                .Where(a => a.FechaEntrega >= inicio && a.FechaEntrega <= fin)
                .OrderBy(a => a.FechaEntrega)
                .ToListAsync();
        }
    }
}
