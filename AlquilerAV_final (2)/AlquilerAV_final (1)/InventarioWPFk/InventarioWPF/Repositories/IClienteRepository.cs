using InventarioWPF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<Cliente> AgregarAsync(Cliente cliente);
        Task<bool> ActualizarAsync(Cliente cliente);
        Task<bool> TieneAlquileresAsync(int id);
        Task<bool> EliminarAsync(int id);
        Task<bool> DesactivarAsync(int id);
    }
}
