using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class CrearClienteDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Identificacion { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
    }
}
