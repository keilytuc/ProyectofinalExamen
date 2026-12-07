using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IDevolucionService
    {
        Task<decimal> RegistrarAsync(CrearDevolucionDto dto);
    }
}
