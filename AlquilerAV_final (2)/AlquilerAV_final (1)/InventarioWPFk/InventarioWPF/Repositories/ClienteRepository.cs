using InventarioWPF.Data;
using InventarioWPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public ClienteRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cliente> AgregarAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var actual = await db.Clientes.FindAsync(cliente.Id);
            if (actual is null) return false;
            actual.Nombre = cliente.Nombre;
            actual.Identificacion = cliente.Identificacion;
            actual.Telefono = cliente.Telefono;
            actual.Correo = cliente.Correo;
            actual.Direccion = cliente.Direccion;
            actual.Activo = cliente.Activo;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TieneAlquileresAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Alquileres.AnyAsync(a => a.ClienteId == id);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var c = await db.Clientes.FindAsync(id);
            if (c is null) return false;
            db.Clientes.Remove(c);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DesactivarAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var c = await db.Clientes.FindAsync(id);
            if (c is null) return false;
            c.Activo = false;
            await db.SaveChangesAsync();
            return true;
        }
    }
}
