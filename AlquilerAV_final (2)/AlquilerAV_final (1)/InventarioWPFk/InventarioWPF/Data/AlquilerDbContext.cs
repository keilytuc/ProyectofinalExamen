using InventarioWPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Data
{
    public class AlquilerDbContext : DbContext
    {
        public AlquilerDbContext(DbContextOptions<AlquilerDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Equipo> Equipos => Set<Equipo>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Alquiler> Alquileres => Set<Alquiler>();
        public DbSet<AlquilerDetalle> AlquilerDetalles => Set<AlquilerDetalle>();
        public DbSet<Devolucion> Devoluciones => Set<Devolucion>();
        public DbSet<DevolucionDetalle> DevolucionDetalles => Set<DevolucionDetalle>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Categoria>(e =>
            {
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(60);
                e.HasIndex(x => x.Nombre).IsUnique();
            });

            mb.Entity<Equipo>(e =>
            {
                e.Property(x => x.Codigo).IsRequired().HasMaxLength(20);
                e.HasIndex(x => x.Codigo).IsUnique();
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
                e.Property(x => x.TarifaDiaria).HasPrecision(18, 2);
                e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
                e.HasOne(x => x.Categoria).WithMany(c => c.Equipos)
                    .HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Equipo_Tarifa", "[TarifaDiaria] > 0");
                    t.HasCheckConstraint("CK_Equipo_Total", "[CantidadTotal] >= 0");
                    t.HasCheckConstraint("CK_Equipo_Disponible", "[CantidadDisponible] >= 0 AND [CantidadDisponible] <= [CantidadTotal]");
                });
            });

            mb.Entity<Cliente>(e =>
            {
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
                e.Property(x => x.Identificacion).HasMaxLength(14);
                e.Property(x => x.Telefono).IsRequired().HasMaxLength(9);
                e.Property(x => x.Correo).HasMaxLength(120);
                e.Property(x => x.Direccion).HasMaxLength(200);
            });

            mb.Entity<Alquiler>(e =>
            {
                e.Property(x => x.FechaEntrega).HasColumnType("date");
                e.Property(x => x.FechaDevolucionPrevista).HasColumnType("date");
                e.Property(x => x.TotalBase).HasPrecision(18, 2);
                e.Property(x => x.TotalRecargos).HasPrecision(18, 2);
                e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Observaciones).HasMaxLength(300);
                e.HasOne(x => x.Cliente).WithMany(c => c.Alquileres)
                    .HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_Alquiler_Fechas", "[FechaEntrega] <= [FechaDevolucionPrevista]"));
            });

            mb.Entity<AlquilerDetalle>(e =>
            {
                e.Property(x => x.TarifaDiaria).HasPrecision(18, 2);
                e.Property(x => x.Subtotal).HasPrecision(18, 2);
                e.HasOne(x => x.Alquiler).WithMany(a => a.Detalles)
                    .HasForeignKey(x => x.AlquilerId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Equipo).WithMany()
                    .HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.AlquilerId, x.EquipoId }).IsUnique();
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Detalle_Cantidad", "[Cantidad] > 0");
                    t.HasCheckConstraint("CK_Detalle_Devuelta", "[CantidadDevuelta] >= 0 AND [CantidadDevuelta] <= [Cantidad]");
                });
            });

            mb.Entity<Devolucion>(e =>
            {
                e.Property(x => x.FechaDevolucion).HasColumnType("date");
                e.Property(x => x.TotalRecargo).HasPrecision(18, 2);
                e.Property(x => x.Observaciones).HasMaxLength(300);
                e.HasOne(x => x.Alquiler).WithMany(a => a.Devoluciones)
                    .HasForeignKey(x => x.AlquilerId).OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<DevolucionDetalle>(e =>
            {
                e.Property(x => x.Recargo).HasPrecision(18, 2);
                e.HasOne(x => x.Devolucion).WithMany(d => d.Detalles)
                    .HasForeignKey(x => x.DevolucionId).OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.AlquilerDetalle).WithMany()
                    .HasForeignKey(x => x.AlquilerDetalleId).OnDelete(DeleteBehavior.NoAction);
                e.ToTable(t => t.HasCheckConstraint("CK_DevDetalle_Cantidad", "[Cantidad] > 0"));
            });
        }
    }
}
