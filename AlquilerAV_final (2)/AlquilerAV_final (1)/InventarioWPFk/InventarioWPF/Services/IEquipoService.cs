using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IEquipoService
    {
        Task<IReadOnlyList<EquipoDto>> ListarAsync();
        Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAsync();
        Task<EquipoDto> CrearAsync(CrearEquipoDto dto);
        Task ActualizarAsync(ActualizarEquipoDto dto);
        Task<string> EliminarAsync(int id);
        Task ValidarImportacionAsync(List<ImportacionEquipoDto> filas);
        Task<int> ImportarAsync(List<ImportacionEquipoDto> filas);
    }
}
