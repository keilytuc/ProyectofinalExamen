using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Models
{
    public class Alquiler
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public int DiasFacturables { get; set; }
        public decimal TotalBase { get; set; }
        public decimal TotalRecargos { get; set; }
        public EstadoAlquiler Estado { get; set; } = EstadoAlquiler.Activo;
        public string? Observaciones { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public List<AlquilerDetalle> Detalles { get; set; } = new();
        public List<Devolucion> Devoluciones { get; set; } = new();
    }
}
