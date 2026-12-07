using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IClienteService
    {
        Task<IReadOnlyList<ClienteDto>> ListarAsync();
        Task<ClienteDto> CrearAsync(CrearClienteDto dto);
        Task ActualizarAsync(ActualizarClienteDto dto);
        Task<string> EliminarAsync(int id);
    }
}
