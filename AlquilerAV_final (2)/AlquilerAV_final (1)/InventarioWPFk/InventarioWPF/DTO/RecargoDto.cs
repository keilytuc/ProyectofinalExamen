using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class RecargoDto
    {
        public DateTime Fecha { get; set; }
        public string Equipo { get; set; } = "";
        public int Cantidad { get; set; }
        public int DiasRetraso { get; set; }
        public decimal TarifaDiaria { get; set; }
        public decimal Recargo { get; set; }
    }
}
