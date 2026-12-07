using InventarioWPF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public interface IAlquilerRepository
    {
        Task<Alquiler> GuardarConStockAsync(Alquiler alquiler);
        Task<Devolucion> GuardarDevolucionAsync(Devolucion devolucion);
        Task<List<Alquiler>> ObtenerTodosAsync();
        Task<Alquiler?> ObtenerPorIdAsync(int id);
        Task<List<Alquiler>> ObtenerPorClienteAsync(int clienteId);
        Task<List<Alquiler>> ObtenerPorFechasAsync(DateTime desde, DateTime hasta);
    }
}
