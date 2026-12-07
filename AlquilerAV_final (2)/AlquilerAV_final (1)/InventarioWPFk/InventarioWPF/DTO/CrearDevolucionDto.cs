using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class CrearDevolucionDto
    {
        public int AlquilerId { get; set; }
        public int AlquilerDetalleId { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
    }
}
