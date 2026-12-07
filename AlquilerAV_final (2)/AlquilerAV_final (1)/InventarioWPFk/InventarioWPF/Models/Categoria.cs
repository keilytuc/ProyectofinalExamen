using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<Equipo> Equipos { get; set; } = new();
    }
}
