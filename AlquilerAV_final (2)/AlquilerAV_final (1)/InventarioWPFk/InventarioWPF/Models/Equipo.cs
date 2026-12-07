using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public decimal TarifaDiaria { get; set; }
        public int CantidadTotal { get; set; }
        public int CantidadDisponible { get; set; }
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Operativo;
        public bool Activo { get; set; } = true;
        public Categoria Categoria { get; set; } = null!;
    }
}
