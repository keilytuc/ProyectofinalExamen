using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class EquipoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal TarifaDiaria { get; set; }
        public int CantidadTotal { get; set; }
        public int CantidadDisponible { get; set; }
        public int CantidadAlquilada { get; set; }
        public string Estado { get; set; } = "Operativo";
        public bool Activo { get; set; } = true;
    }
}
