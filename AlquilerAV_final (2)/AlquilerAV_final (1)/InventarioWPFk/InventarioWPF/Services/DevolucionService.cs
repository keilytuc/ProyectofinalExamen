using InventarioWPF.DTO;
using InventarioWPF.Models;
using InventarioWPF.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public class DevolucionService : IDevolucionService
    {
        private readonly IAlquilerRepository _alquilerRepository;

        public DevolucionService(IAlquilerRepository alquilerRepository)
        {
            _alquilerRepository = alquilerRepository;
        }

        public async Task<decimal> RegistrarAsync(CrearDevolucionDto dto)
        {
            var alquiler = await _alquilerRepository.ObtenerPorIdAsync(dto.AlquilerId);
            if (alquiler is null)
                throw new ArgumentException("Selecciona un alquiler.");
            if (alquiler.Estado == EstadoAlquiler.Cerrado)
                throw new ArgumentException("El alquiler ya está cerrado.");

            if (dto.FechaDevolucion.Date < alquiler.FechaEntrega.Date)
                throw new ArgumentException("La fecha de devolución debe ser igual o posterior al día en que se entrega el equipo.");
            if (dto.FechaDevolucion.Date > DateTime.Today)
                throw new ArgumentException("La devolución debe registrarse con la fecha de hoy o una fecha anterior.");

            var detalle = alquiler.Detalles.FirstOrDefault(d => d.Id == dto.AlquilerDetalleId);
            if (detalle is null)
                throw new ArgumentException("Elige el equipo que nos está devolviendo el cliente.");

            int pendiente = detalle.Cantidad - detalle.CantidadDevuelta;
            if (dto.Cantidad <= 0)
                throw new ArgumentException("Ingresa al menos una unidad para poder continuar.");
            if (dto.Cantidad > pendiente)
                throw new ArgumentException($"Solo quedan {pendiente} unidades pendientes de {detalle.Equipo.Codigo}.");

            int diasRetraso = CalcularDiasRetraso(alquiler.FechaDevolucionPrevista, dto.FechaDevolucion);
            decimal recargo = CalcularRecargo(diasRetraso, detalle.TarifaDiaria, dto.Cantidad);

            var devolucion = new Devolucion()
            {
                AlquilerId = alquiler.Id,
                FechaDevolucion = dto.FechaDevolucion.Date,
                TotalRecargo = recargo,
                Observaciones = dto.Observaciones
            };
            devolucion.Detalles.Add(new DevolucionDetalle()
            {
                AlquilerDetalleId = detalle.Id,
                Cantidad = dto.Cantidad,
                DiasRetraso = diasRetraso,
                Recargo = recargo
            });

            await _alquilerRepository.GuardarDevolucionAsync(devolucion);
            return recargo;
        }

        // Los días de demora deben expresarse en números enteros y ser iguales o mayores a cero
        public static int CalcularDiasRetraso(DateTime fechaPrevista, DateTime fechaReal)
        {
            int dias = (fechaReal.Date - fechaPrevista.Date).Days;
            if (dias < 0) dias = 0;
            return dias;
        }

        // El cargo por demora se calcula aplicando el 20 % de la tarifa diaria por cada día de retraso y unidad
        public static decimal CalcularRecargo(int diasRetraso, decimal tarifa, int cantidad)
        {
            if (diasRetraso <= 0 || cantidad <= 0) return 0;
            return Math.Round(diasRetraso * tarifa * 0.20m * cantidad, 2);
        }
    }
}
