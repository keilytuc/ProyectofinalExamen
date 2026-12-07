using InventarioWPF.Data;
using InventarioWPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public class EquipoRepository : IEquipoRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public EquipoRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<Equipo>> ObtenerTodosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            var equipos = await db.Equipos.AsNoTracking()
                .Include(e => e.Categoria)
                .OrderBy(e => e.Codigo)
                .ToListAsync();
            return equipos;
        }

        public async Task<Equipo?> ObtenerPorIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Equipos.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Categoria>> ObtenerCategoriasAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<bool> ExisteCodigoAsync(string codigo, int idExcluir)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Equipos.AnyAsync(e => e.Codigo == codigo && e.Id != idExcluir);
        }

        public async Task<Equipo> AgregarAsync(Equipo equipo)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.Equipos.Add(equipo);
            await db.SaveChangesAsync();
            return equipo;
        }

        public async Task AgregarVariosAsync(List<Equipo> equipos)
        {
            // Si un solo equipo tiene un error, no se agrega ninguno
            await using var db = await _factory.CreateDbContextAsync();
            db.Equipos.AddRange(equipos);
            await db.SaveChangesAsync();
        }

        public async Task<bool> ActualizarAsync(Equipo equipo)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var actual = await db.Equipos.FindAsync(equipo.Id);
            if (actual is null) return false;

            int alquiladas = actual.CantidadTotal - actual.CantidadDisponible;

            actual.Codigo = equipo.Codigo;
            actual.Nombre = equipo.Nombre;
            actual.CategoriaId = equipo.CategoriaId;
            actual.TarifaDiaria = equipo.TarifaDiaria;
            actual.CantidadTotal = equipo.CantidadTotal;
            actual.CantidadDisponible = equipo.CantidadTotal - alquiladas;
            actual.Estado = equipo.Estado;
            actual.Activo = equipo.Activo;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TieneAlquileresAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.AlquilerDetalles.AnyAsync(d => d.EquipoId == id);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var e = await db.Equipos.FindAsync(id);
            if (e is null) return false;
            db.Equipos.Remove(e);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DesactivarAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var e = await db.Equipos.FindAsync(id);
            if (e is null) return false;
            e.Activo = false;
            await db.SaveChangesAsync();
            return true;
        }
    }
}
