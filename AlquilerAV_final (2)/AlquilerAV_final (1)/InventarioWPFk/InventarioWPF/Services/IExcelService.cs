using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IExcelService
    {
        Task<List<ImportacionEquipoDto>> LeerEquiposAsync(string ruta);
        Task ExportarEquiposAsync(IEnumerable<EquipoDto> equipos, string ruta);
        Task ExportarAlquileresAsync(IEnumerable<AlquilerDto> alquileres, string ruta);
        Task CrearPlantillaAsync(string ruta);
    }
}
