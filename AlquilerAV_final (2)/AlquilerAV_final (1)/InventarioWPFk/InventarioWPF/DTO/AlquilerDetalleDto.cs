using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class AlquilerDetalleDto
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Equipo { get; set; } = "";
        public int Cantidad { get; set; }
        public int CantidadDevuelta { get; set; }
        public int Pendiente { get; set; }
        public decimal TarifaDiaria { get; set; }
        public decimal Subtotal { get; set; }
    }
}
