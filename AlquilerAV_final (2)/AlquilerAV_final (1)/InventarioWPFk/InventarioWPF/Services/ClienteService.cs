using InventarioWPF.DTO;
using InventarioWPF.Models;
using InventarioWPF.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ClienteDto>> ListarAsync()
        {
            var lista = await _repository.ObtenerTodosAsync();
            return lista.Select(c => new ClienteDto()
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Identificacion = c.Identificacion,
                Telefono = c.Telefono,
                Correo = c.Correo,
                Direccion = c.Direccion,
                Activo = c.Activo
            }).ToList();
        }

        public async Task<ClienteDto> CrearAsync(CrearClienteDto dto)
        {
            Validar(dto.Nombre, dto.Identificacion, dto.Telefono, dto.Correo);

            var clienteNuevo = new Cliente()
            {
                Nombre = dto.Nombre.Trim(),
                Identificacion = LimpiarIdentificacion(dto.Identificacion),
                Telefono = FormatoTelefono(dto.Telefono),
                Correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim(),
                Direccion = string.IsNullOrWhiteSpace(dto.Direccion) ? null : dto.Direccion.Trim(),
                Activo = true
            };
            var agregado = await _repository.AgregarAsync(clienteNuevo);

            return new ClienteDto()
            {
                Id = agregado.Id,
                Nombre = agregado.Nombre,
                Identificacion = agregado.Identificacion,
                Telefono = agregado.Telefono,
                Correo = agregado.Correo,
                Direccion = agregado.Direccion,
                Activo = agregado.Activo
            };
        }

        public async Task ActualizarAsync(ActualizarClienteDto dto)
        {
            Validar(dto.Nombre, dto.Identificacion, dto.Telefono, dto.Correo);

            var clienteActualizar = new Cliente()
            {
                Id = dto.Id,
                Nombre = dto.Nombre.Trim(),
                Identificacion = LimpiarIdentificacion(dto.Identificacion),
                Telefono = FormatoTelefono(dto.Telefono),
                Correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim(),
                Direccion = string.IsNullOrWhiteSpace(dto.Direccion) ? null : dto.Direccion.Trim(),
                Activo = dto.Activo
            };
            var result = await _repository.ActualizarAsync(clienteActualizar);
            if (!result)
                throw new KeyNotFoundException("Cliente inexistente");
        }

        public async Task<string> EliminarAsync(int id)
        {
            var cliente = await _repository.ObtenerPorIdAsync(id);
            if (cliente is null)
                throw new KeyNotFoundException("Cliente inexistente");

            // La información se mantiene guardada en el historial, pero se desactiva en lugar de eliminarse
            if (await _repository.TieneAlquileresAsync(id))
            {
                await _repository.DesactivarAsync(id);
                return $"{cliente.Nombre} tiene alquileres, se desactivó.";
            }

            await _repository.EliminarAsync(id);
            return $"{cliente.Nombre} eliminado.";
        }

        //Metodos privados

        private void Validar(string nombre, string? identificacion, string telefono, string? correo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            var id = LimpiarIdentificacion(identificacion);
            if (id != null && ((id.Length != 13 && id.Length != 14) || !id.All(char.IsDigit)))
                throw new ArgumentException("El DNI debe tener 13 dígitos o el RTN 14 dígitos.");

            var tel = telefono.Replace("-", "").Replace(" ", "");
            if (tel.Length != 8 || !tel.All(char.IsDigit))
                throw new ArgumentException("El teléfono debe tener 8 dígitos.");

            if (!string.IsNullOrWhiteSpace(correo) && !correo.Contains("@"))
                throw new ArgumentException("El correo no es válido.");
        }

        private string? LimpiarIdentificacion(string? identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion)) return null;
            return identificacion.Replace("-", "").Replace(" ", "");
        }

        private string FormatoTelefono(string telefono)
        {
            var tel = telefono.Replace("-", "").Replace(" ", "");
            return tel.Substring(0, 4) + "-" + tel.Substring(4);
        }
    }
}
