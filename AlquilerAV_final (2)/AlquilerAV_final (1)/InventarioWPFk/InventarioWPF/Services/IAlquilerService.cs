using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IAlquilerService
    {
        Task<int> ConfirmarAsync(CrearAlquilerDto dto);
        Task<IReadOnlyList<AlquilerDto>> ListarAsync();
        Task<AlquilerDto?> ObtenerAsync(int id);
        Task<IReadOnlyList<AlquilerDto>> ListarPorClienteAsync(int clienteId);
        Task<IReadOnlyList<AlquilerDto>> ListarPorFechasAsync(DateTime desde, DateTime hasta);
    }
}
