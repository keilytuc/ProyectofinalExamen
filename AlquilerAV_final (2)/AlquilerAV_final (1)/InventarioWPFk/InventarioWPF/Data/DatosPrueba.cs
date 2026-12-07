using InventarioWPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Data
{
    // Son datos de ejemplo que el sistema agrega automáticamente la primera vez que se inicia el programa, para poder probar sus diferentes funciones
    public static class DatosPrueba
    {
        public static async Task CargarAsync(AlquilerDbContext db)
        {
            if (!await db.Categorias.AnyAsync())
            {
                db.Categorias.Add(new Categoria { Nombre = "Cámaras" });
                db.Categorias.Add(new Categoria { Nombre = "Proyectores" });
                db.Categorias.Add(new Categoria { Nombre = "Micrófonos" });
                db.Categorias.Add(new Categoria { Nombre = "Parlantes" });
                db.Categorias.Add(new Categoria { Nombre = "Accesorios" });
                await db.SaveChangesAsync();
            }

            if (!await db.Equipos.AnyAsync())
            {
                var camaras = await db.Categorias.FirstAsync(c => c.Nombre == "Cámaras");
                var proyectores = await db.Categorias.FirstAsync(c => c.Nombre == "Proyectores");
                var microfonos = await db.Categorias.FirstAsync(c => c.Nombre == "Micrófonos");
                var parlantes = await db.Categorias.FirstAsync(c => c.Nombre == "Parlantes");
                var accesorios = await db.Categorias.FirstAsync(c => c.Nombre == "Accesorios");

                db.Equipos.Add(new Equipo { Codigo = "CAM-001", Nombre = "Cámara Sony FX30", CategoriaId = camaras.Id, TarifaDiaria = 1800, CantidadTotal = 3, CantidadDisponible = 3 });
                db.Equipos.Add(new Equipo { Codigo = "CAM-002", Nombre = "Cámara Canon EOS R6", CategoriaId = camaras.Id, TarifaDiaria = 2200, CantidadTotal = 2, CantidadDisponible = 2 });
                db.Equipos.Add(new Equipo { Codigo = "PRO-001", Nombre = "Proyector Epson 5000 lúmenes", CategoriaId = proyectores.Id, TarifaDiaria = 1200, CantidadTotal = 5, CantidadDisponible = 5 });
                db.Equipos.Add(new Equipo { Codigo = "PRO-002", Nombre = "Proyector BenQ 3600 lúmenes", CategoriaId = proyectores.Id, TarifaDiaria = 750, CantidadTotal = 4, CantidadDisponible = 4 });
                db.Equipos.Add(new Equipo { Codigo = "MIC-001", Nombre = "Micrófono inalámbrico Shure", CategoriaId = microfonos.Id, TarifaDiaria = 450, CantidadTotal = 10, CantidadDisponible = 10 });
                db.Equipos.Add(new Equipo { Codigo = "MIC-002", Nombre = "Micrófono de solapa Rode", CategoriaId = microfonos.Id, TarifaDiaria = 380, CantidadTotal = 6, CantidadDisponible = 6 });
                db.Equipos.Add(new Equipo { Codigo = "PAR-001", Nombre = "Parlante JBL EON715", CategoriaId = parlantes.Id, TarifaDiaria = 900, CantidadTotal = 8, CantidadDisponible = 8 });
                db.Equipos.Add(new Equipo { Codigo = "PAR-002", Nombre = "Subwoofer JBL EON718S", CategoriaId = parlantes.Id, TarifaDiaria = 1100, CantidadTotal = 4, CantidadDisponible = 4 });
                db.Equipos.Add(new Equipo { Codigo = "ACC-001", Nombre = "Trípode Manfrotto", CategoriaId = accesorios.Id, TarifaDiaria = 200, CantidadTotal = 6, CantidadDisponible = 6 });
                db.Equipos.Add(new Equipo { Codigo = "ACC-002", Nombre = "Pantalla de proyección 120\"", CategoriaId = accesorios.Id, TarifaDiaria = 350, CantidadTotal = 5, CantidadDisponible = 5 });
                db.Equipos.Add(new Equipo { Codigo = "ACC-003", Nombre = "Consola Yamaha MG12XU", CategoriaId = accesorios.Id, TarifaDiaria = 650, CantidadTotal = 1, CantidadDisponible = 1, Estado = EstadoEquipo.Danado });
                await db.SaveChangesAsync();
            }

            if (!await db.Clientes.AnyAsync())
            {
                db.Clientes.Add(new Cliente { Nombre = "Eventos Lempira S. de R.L.", Identificacion = "08019015123456", Telefono = "2231-4567", Correo = "reservas@eventoslempira.hn", Direccion = "Blvd. Morazán, Tegucigalpa" });
                db.Clientes.Add(new Cliente { Nombre = "María José Hernández", Identificacion = "0801199012345", Telefono = "9876-5432", Correo = "mariajose.h@gmail.com", Direccion = "Col. Kennedy, Tegucigalpa" });
                db.Clientes.Add(new Cliente { Nombre = "Iglesia Vida Nueva SPS", Identificacion = "05019005654321", Telefono = "2550-1122", Direccion = "San Pedro Sula" });
                db.Clientes.Add(new Cliente { Nombre = "Carlos Alberto Mejía", Identificacion = "0501198806789", Telefono = "3344-5566", Direccion = "La Ceiba" });
                db.Clientes.Add(new Cliente { Nombre = "Producciones Copán", Telefono = "2651-0000", Direccion = "Copán Ruinas", Activo = false });
                await db.SaveChangesAsync();
            }
        }
    }
}
