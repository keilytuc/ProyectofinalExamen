using InventarioWPF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Repositories
{
    public interface IEquipoRepository
    {
        Task<List<Equipo>> ObtenerTodosAsync();
        Task<Equipo?> ObtenerPorIdAsync(int id);
        Task<List<Categoria>> ObtenerCategoriasAsync();
        Task<bool> ExisteCodigoAsync(string codigo, int idExcluir);
        Task<Equipo> AgregarAsync(Equipo equipo);
        Task AgregarVariosAsync(List<Equipo> equipos);
        Task<bool> ActualizarAsync(Equipo equipo);
        Task<bool> TieneAlquileresAsync(int id);
        Task<bool> EliminarAsync(int id);
        Task<bool> DesactivarAsync(int id);
    }
}
