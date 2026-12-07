using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Models
{
    public class AlquilerDetalle
    {
        public int Id { get; set; }
        public int AlquilerId { get; set; }
        public int EquipoId { get; set; }
        public int Cantidad { get; set; }
        public decimal TarifaDiaria { get; set; } // Tarifa diaria del equipo alquilado
        public decimal Subtotal { get; set; }
        public int CantidadDevuelta { get; set; }
        public Alquiler Alquiler { get; set; } = null!;
        public Equipo Equipo { get; set; } = null!;
    }
}
