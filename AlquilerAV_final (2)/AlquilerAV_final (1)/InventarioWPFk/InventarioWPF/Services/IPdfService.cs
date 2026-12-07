using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IPdfService
    {
        Task GenerarComprobanteAsync(AlquilerDto alquiler, string ruta);
        Task GenerarReporteIngresosAsync(DateTime desde, DateTime hasta, IReadOnlyList<AlquilerDto> alquileres, string ruta);
    }
}
