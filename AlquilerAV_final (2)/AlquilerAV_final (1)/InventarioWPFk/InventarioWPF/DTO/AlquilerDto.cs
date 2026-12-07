using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.DTO
{
    public class AlquilerDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string Cliente { get; set; } = "";
        public string ClienteIdentificacion { get; set; } = "";
        public string ClienteTelefono { get; set; } = "";
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public int DiasFacturables { get; set; }
        public decimal TotalBase { get; set; }
        public decimal TotalRecargos { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "";
        public int Pendientes { get; set; }
        public int DiasRetraso { get; set; }
        public string? Observaciones { get; set; }
        public List<AlquilerDetalleDto> Detalles { get; set; } = new();
        public List<RecargoDto> Recargos { get; set; } = new();
    }
}
