using InventarioWPF.DTO;
using InventarioWPF.Models;
using InventarioWPF.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public class AlquilerService : IAlquilerService
    {
        private readonly IAlquilerRepository _alquilerRepository;
        private readonly IEquipoRepository _equipoRepository;
        private readonly IClienteRepository _clienteRepository;

        public AlquilerService(IAlquilerRepository alquilerRepository, IEquipoRepository equipoRepository, IClienteRepository clienteRepository)
        {
            _alquilerRepository = alquilerRepository;
            _equipoRepository = equipoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<int> ConfirmarAsync(CrearAlquilerDto dto)
        {
            var cliente = await _clienteRepository.ObtenerPorIdAsync(dto.ClienteId);
            if (cliente is null)
                throw new ArgumentException("Selecciona un cliente.");
            if (!cliente.Activo)
                throw new ArgumentException("El cliente está inactivo, no se le puede alquilar.");

            if (dto.FechaEntrega.Date > dto.FechaDevolucionPrevista.Date)
                throw new ArgumentException("Pues la fecha de entrega debe ser menor o igual a la fecha de devolución prevista.");

            if (dto.Lineas.Count == 0)
                throw new ArgumentException("Agrega al menos un equipo al alquiler.");

            // Los equipos duplicados se agrupan sumando sus unidades
            var lineas = dto.Lineas
                .GroupBy(l => l.EquipoId)
                .Select(g => new { EquipoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                .ToList();

            int dias = CalcularDias(dto.FechaEntrega, dto.FechaDevolucionPrevista);

            var alquiler = new Alquiler()
            {
                ClienteId = cliente.Id,
                FechaRegistro = DateTime.Now,
                FechaEntrega = dto.FechaEntrega.Date,
                FechaDevolucionPrevista = dto.FechaDevolucionPrevista.Date,
                DiasFacturables = dias,
                Estado = EstadoAlquiler.Activo,
                Observaciones = dto.Observaciones
            };

            foreach (var l in lineas)
            {
                if (l.Cantidad <= 0)
                    throw new ArgumentException("Cada cantidad de equipo debe ser mayor a cero.");

                var equipo = await _equipoRepository.ObtenerPorIdAsync(l.EquipoId);
                if (equipo is null)
                    throw new ArgumentException("Uno de los equipos no esta disponible.");
                if (!equipo.Activo || equipo.Estado != EstadoEquipo.Operativo)
                    throw new ArgumentException($"{equipo.Codigo} no está disponible para alquilar.");
                if (l.Cantidad > equipo.CantidadDisponible)
                    throw new ArgumentException($"No hay suficientes unidades de {equipo.Codigo}. Disponibles: {equipo.CantidadDisponible}.");

                alquiler.Detalles.Add(new AlquilerDetalle()
                {
                    EquipoId = equipo.Id,
                    Cantidad = l.Cantidad,
                    TarifaDiaria = equipo.TarifaDiaria, // Guardamos la tarifa diaria del equipo en el momento del alquiler
                    Subtotal = CalcularSubtotal(dias, equipo.TarifaDiaria, l.Cantidad)
                });
            }

            alquiler.TotalBase = alquiler.Detalles.Sum(d => d.Subtotal);

            var guardado = await _alquilerRepository.GuardarConStockAsync(alquiler);
            return guardado.Id;
        }

        public async Task<IReadOnlyList<AlquilerDto>> ListarAsync()
        {
            var lista = await _alquilerRepository.ObtenerTodosAsync();
            return lista.Select(a => ConvertirADto(a)).ToList();
        }

        public async Task<AlquilerDto?> ObtenerAsync(int id)
        {
            var a = await _alquilerRepository.ObtenerPorIdAsync(id);
            if (a is null) return null;

            var dto = ConvertirADto(a);

            // Cargos adicionales por devolución
            foreach (var dev in a.Devoluciones.OrderBy(d => d.FechaDevolucion))
            {
                foreach (var dd in dev.Detalles)
                {
                    var linea = a.Detalles.FirstOrDefault(d => d.Id == dd.AlquilerDetalleId);
                    dto.Recargos.Add(new RecargoDto()
                    {
                        Fecha = dev.FechaDevolucion,
                        Equipo = linea?.Equipo.Nombre ?? "",
                        Cantidad = dd.Cantidad,
                        DiasRetraso = dd.DiasRetraso,
                        TarifaDiaria = linea?.TarifaDiaria ?? 0,
                        Recargo = dd.Recargo
                    });
                }
            }
            return dto;
        }

        public async Task<IReadOnlyList<AlquilerDto>> ListarPorClienteAsync(int clienteId)
        {
            var lista = await _alquilerRepository.ObtenerPorClienteAsync(clienteId);
            return lista.Select(a => ConvertirADto(a)).ToList();
        }

        public async Task<IReadOnlyList<AlquilerDto>> ListarPorFechasAsync(DateTime desde, DateTime hasta)
        {
            if (desde.Date > hasta.Date)
                throw new ArgumentException("La fecha de inicio no puede ser posterior a la fecha de finalización.");

            var lista = await _alquilerRepository.ObtenerPorFechasAsync(desde, hasta);
            return lista.Select(a => ConvertirADto(a)).ToList();
        }

        // Duración mínima de alquiler: 1 día
        public static int CalcularDias(DateTime entrega, DateTime devolucion)
        {
            int dias = (devolucion.Date - entrega.Date).Days;
            if (dias < 1) dias = 1;
            return dias;
        }

        // Costo total del alquiler = días × tarifa diaria × cantidad
        public static decimal CalcularSubtotal(int dias, decimal tarifa, int cantidad)
        {
            return dias * tarifa * cantidad;
        }

        //Metodos privados

        private AlquilerDto ConvertirADto(Alquiler a)
        {
            var dto = new AlquilerDto()
            {
                Id = a.Id,
                ClienteId = a.ClienteId,
                Cliente = a.Cliente.Nombre,
                ClienteIdentificacion = a.Cliente.Identificacion ?? "",
                ClienteTelefono = a.Cliente.Telefono,
                FechaEntrega = a.FechaEntrega,
                FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                DiasFacturables = a.DiasFacturables,
                TotalBase = a.TotalBase,
                TotalRecargos = a.TotalRecargos,
                Total = a.TotalBase + a.TotalRecargos,
                Pendientes = a.Detalles.Sum(d => d.Cantidad - d.CantidadDevuelta),
                Observaciones = a.Observaciones
            };

            // El estado de vencimiento se calcula automáticamente según la fecha actual
            if (a.Estado == EstadoAlquiler.Cerrado)
                dto.Estado = "Cerrado";
            else if (a.FechaDevolucionPrevista.Date < DateTime.Today)
                dto.Estado = "Vencido";
            else
                dto.Estado = "Activo";

            if (dto.Estado == "Vencido")
                dto.DiasRetraso = (DateTime.Today - a.FechaDevolucionPrevista.Date).Days;

            foreach (var d in a.Detalles)
            {
                dto.Detalles.Add(new AlquilerDetalleDto()
                {
                    Id = d.Id,
                    EquipoId = d.EquipoId,
                    Codigo = d.Equipo.Codigo,
                    Equipo = d.Equipo.Nombre,
                    Cantidad = d.Cantidad,
                    CantidadDevuelta = d.CantidadDevuelta,
                    Pendiente = d.Cantidad - d.CantidadDevuelta,
                    TarifaDiaria = d.TarifaDiaria,
                    Subtotal = d.Subtotal
                });
            }
            return dto;
        }
    }
}
