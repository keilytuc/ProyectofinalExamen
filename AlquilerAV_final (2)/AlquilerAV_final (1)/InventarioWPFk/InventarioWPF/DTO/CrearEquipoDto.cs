using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class CrearEquipoDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public decimal TarifaDiaria { get; set; }
        public int CantidadTotal { get; set; }
        public string Estado { get; set; } = "Operativo";
    }
}
