using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class LineaAlquilerDto
    {
        public int EquipoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
        public int Disponible { get; set; }
        public decimal TarifaDiaria { get; set; }
        public decimal Subtotal { get; set; }
    }
}
