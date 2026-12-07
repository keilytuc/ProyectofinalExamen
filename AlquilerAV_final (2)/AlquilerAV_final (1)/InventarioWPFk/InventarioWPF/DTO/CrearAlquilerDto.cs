using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class CrearAlquilerDto
    {
        public int ClienteId { get; set; }
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public string? Observaciones { get; set; }
        public List<LineaAlquilerDto> Lineas { get; set; } = new();
    }
}
