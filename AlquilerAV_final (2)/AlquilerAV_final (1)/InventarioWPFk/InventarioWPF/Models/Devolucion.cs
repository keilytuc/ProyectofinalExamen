using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Models
{
    public class Devolucion
    {
        public int Id { get; set; }
        public int AlquilerId { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public decimal TotalRecargo { get; set; }
        public string? Observaciones { get; set; }
        public Alquiler Alquiler { get; set; } = null!;
        public List<DevolucionDetalle> Detalles { get; set; } = new();
    }
}
