using InventarioWPF.DTO;
using InventarioWPF.Models;
using InventarioWPF.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly IEquipoRepository _repository;

        public EquipoService(IEquipoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<EquipoDto>> ListarAsync()
        {
            var lista = await _repository.ObtenerTodosAsync();
            var listaDto = lista.Select(e => new EquipoDto()
            {
                Id = e.Id,
                Codigo = e.Codigo,
                Nombre = e.Nombre,
                CategoriaId = e.CategoriaId,
                Categoria = e.Categoria.Nombre,
                TarifaDiaria = e.TarifaDiaria,
                CantidadTotal = e.CantidadTotal,
                CantidadDisponible = e.CantidadDisponible,
                CantidadAlquilada = e.CantidadTotal - e.CantidadDisponible,
                Estado = EstadoATexto(e.Estado),
                Activo = e.Activo
            });
            return listaDto.ToList();
        }

        public async Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAsync()
        {
            var categorias = await _repository.ObtenerCategoriasAsync();
            return categorias.Select(c => new CategoriaDto() { Id = c.Id, Nombre = c.Nombre }).ToList();
        }

        public async Task<EquipoDto> CrearAsync(CrearEquipoDto dto)
        {
            var codigo = dto.Codigo.Trim().ToUpper();
            Validar(codigo, dto.Nombre, dto.CategoriaId, dto.TarifaDiaria, dto.CantidadTotal);

            if (await _repository.ExisteCodigoAsync(codigo, 0))
                throw new ArgumentException($"Ya existe un equipo con el código {codigo}.");

            var equipoNuevo = new Equipo()
            {
                Codigo = codigo,
                Nombre = dto.Nombre.Trim(),
                CategoriaId = dto.CategoriaId,
                TarifaDiaria = dto.TarifaDiaria,
                CantidadTotal = dto.CantidadTotal,
                CantidadDisponible = dto.CantidadTotal,
                Estado = TextoAEstado(dto.Estado),
                Activo = true
            };
            var agregado = await _repository.AgregarAsync(equipoNuevo);

            return new EquipoDto()
            {
                Id = agregado.Id,
                Codigo = agregado.Codigo,
                Nombre = agregado.Nombre,
                CategoriaId = agregado.CategoriaId,
                TarifaDiaria = agregado.TarifaDiaria,
                CantidadTotal = agregado.CantidadTotal,
                CantidadDisponible = agregado.CantidadDisponible,
                Estado = EstadoATexto(agregado.Estado),
                Activo = agregado.Activo
            };
        }

        public async Task ActualizarAsync(ActualizarEquipoDto dto)
        {
            var codigo = dto.Codigo.Trim().ToUpper();
            Validar(codigo, dto.Nombre, dto.CategoriaId, dto.TarifaDiaria, dto.CantidadTotal);

            if (await _repository.ExisteCodigoAsync(codigo, dto.Id))
                throw new ArgumentException($"Ya existe otro equipo con el código {codigo}.");

            var actual = await _repository.ObtenerPorIdAsync(dto.Id);
            if (actual is null)
                throw new KeyNotFoundException("Equipo inexistente");

            // Si el equipo tiene alquileres, no se puede eliminar, pero se puede desactivar
            int alquiladas = actual.CantidadTotal - actual.CantidadDisponible;
            if (dto.CantidadTotal < alquiladas)
                throw new ArgumentException($"Hay {alquiladas} unidades alquiladas, el total no puede ser menor.");

            var equipoActualizar = new Equipo()
            {
                Id = dto.Id,
                Codigo = codigo,
                Nombre = dto.Nombre.Trim(),
                CategoriaId = dto.CategoriaId,
                TarifaDiaria = dto.TarifaDiaria,
                CantidadTotal = dto.CantidadTotal,
                Estado = TextoAEstado(dto.Estado),
                Activo = dto.Activo
            };
            var result = await _repository.ActualizarAsync(equipoActualizar);
            if (!result)
                throw new KeyNotFoundException("Actualizacion invalida");
        }

        public async Task<string> EliminarAsync(int id)
        {
            var equipo = await _repository.ObtenerPorIdAsync(id);
            if (equipo is null)
                throw new KeyNotFoundException("Equipo inexistente");

            // Si el equipo tiene alquileres, no se puede eliminar, pero se puede desactivar
            if (await _repository.TieneAlquileresAsync(id))
            {
                if (equipo.CantidadDisponible < equipo.CantidadTotal)
                    throw new ArgumentException("El equipo tiene unidades alquiladas, no se puede desactivar.");

                await _repository.DesactivarAsync(id);
                return $"{equipo.Codigo} tiene alquileres, se desactivó.";
            }

            await _repository.EliminarAsync(id);
            return $"{equipo.Codigo} eliminado.";
        }

        public async Task ValidarImportacionAsync(List<ImportacionEquipoDto> filas)
        {
            var existentes = (await _repository.ObtenerTodosAsync()).Select(e => e.Codigo.ToUpper()).ToList();
            var categorias = await _repository.ObtenerCategoriasAsync();
            var codigosArchivo = new List<string>();

            foreach (var f in filas)
            {
                if (!f.EsValida)
                {
                    codigosArchivo.Add(f.Codigo.ToUpper());
                    continue;
                }

                var cat = categorias.FirstOrDefault(c => c.Nombre.ToLower() == f.Categoria.ToLower());

                if (existentes.Contains(f.Codigo.ToUpper())) f.Error = "El código ya existe en el catálogo.";
                else if (codigosArchivo.Contains(f.Codigo.ToUpper())) f.Error = "Código repetido en el archivo.";
                else if (cat is null) f.Error = $"La categoría '{f.Categoria}' no existe.";
                else f.CategoriaId = cat.Id;

                codigosArchivo.Add(f.Codigo.ToUpper());
            }
        }

        public async Task<int> ImportarAsync(List<ImportacionEquipoDto> filas)
        {
            var nuevos = filas.Where(f => f.EsValida).Select(f => new Equipo()
            {
                Codigo = f.Codigo.ToUpper(),
                Nombre = f.Nombre,
                CategoriaId = f.CategoriaId,
                TarifaDiaria = f.TarifaDiaria,
                CantidadTotal = f.CantidadTotal,
                CantidadDisponible = f.CantidadTotal,
                Estado = TextoAEstado(f.Estado),
                Activo = true
            }).ToList();

            if (nuevos.Count == 0)
                throw new ArgumentException("No hay datos para importar en el archivo.");

            await _repository.AgregarVariosAsync(nuevos);
            return nuevos.Count;
        }

        //Metodos privados

        private void Validar(string codigo, string nombre, int categoriaId, decimal tarifa, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código es obligatorio.");
            if (codigo.Length > 20)
                throw new ArgumentException("El código no puede tener más de 20 caracteres.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (categoriaId <= 0)
                throw new ArgumentException("Seleccione una categoría.");
            if (tarifa <= 0)
                throw new ArgumentException("El precio por día debe ser mayor que cero.");
            if (cantidad < 0)
                throw new ArgumentException("La cantidad de equipos no puede tener valores negativos.");
        }

        private string EstadoATexto(EstadoEquipo estado)
        {
            if (estado == EstadoEquipo.EnMantenimiento) return "En mantenimiento";
            if (estado == EstadoEquipo.Danado) return "Dañado";
            return "Operativo";
        }

        private EstadoEquipo TextoAEstado(string texto)
        {
            if (texto == "En mantenimiento") return EstadoEquipo.EnMantenimiento;
            if (texto == "Dañado") return EstadoEquipo.Danado;
            return EstadoEquipo.Operativo;
        }
    }
}
