using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class ActualizarClienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Identificacion { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
