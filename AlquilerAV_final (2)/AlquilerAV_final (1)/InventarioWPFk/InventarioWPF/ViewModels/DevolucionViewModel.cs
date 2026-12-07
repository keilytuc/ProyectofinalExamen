using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioWPF.DTO;
using InventarioWPF.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace InventarioWPF.ViewModels
{
    public partial class DevolucionViewModel : ObservableObject
    {
        //Variables

        private readonly IAlquilerService _alquilerService;
        private readonly IDevolucionService _devolucionService;

        public ObservableCollection<AlquilerDto> AlquileresPendientes { get; } = new();
        public ObservableCollection<AlquilerDetalleDto> Lineas { get; } = new();

        //Propiedades

        [ObservableProperty]
        private AlquilerDto? _alquilerSeleccionado;

        [ObservableProperty]
        private AlquilerDetalleDto? _lineaSeleccionada;

        [ObservableProperty]
        private string _cantidadTexto = "1";

        [ObservableProperty]
        private DateTime? _fechaDevolucion = DateTime.Today;

        [ObservableProperty]
        private string _desglose = string.Empty;

        [ObservableProperty]
        private string _mensajeError = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _noHayPendientes;

        //Constructor

        public DevolucionViewModel(IAlquilerService alquilerService, IDevolucionService devolucionService)
        {
            _alquilerService = alquilerService;
            _devolucionService = devolucionService;
        }

        //Metodos publicos

        public async Task CargarDatos()
        {
            try
            {
                StatusMessage = "Cargando...";
                AlquileresPendientes.Clear();
                Lineas.Clear();
                foreach (var a in await _alquilerService.ListarAsync())
                {
                    if (a.Estado != "Cerrado") AlquileresPendientes.Add(a);
                }
                NoHayPendientes = AlquileresPendientes.Count == 0;
                StatusMessage = "Listo.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        partial void OnAlquilerSeleccionadoChanged(AlquilerDto? value)
        {
            Lineas.Clear();
            Desglose = string.Empty;
            if (value == null) return;
            foreach (var d in value.Detalles)
            {
                if (d.Pendiente > 0) Lineas.Add(d);
            }
        }

        partial void OnLineaSeleccionadaChanged(AlquilerDetalleDto? value)
        {
            if (value != null) CantidadTexto = value.Pendiente.ToString();
            CalcularDesglose();
        }

        partial void OnCantidadTextoChanged(string value)
        {
            CalcularDesglose();
        }

        partial void OnFechaDevolucionChanged(DateTime? value)
        {
            CalcularDesglose();
        }

        [RelayCommand]
        private async Task Registrar()
        {
            MensajeError = string.Empty;
            if (AlquilerSeleccionado == null)
            {
                MensajeError = "Seleccione un alquiler.";
                return;
            }
            if (LineaSeleccionada == null)
            {
                MensajeError = "Seleccione el equipo que se está devolviendo.";
                return;
            }
            if (!int.TryParse(CantidadTexto, out int cantidad) || cantidad <= 0)
            {
                MensajeError = "Ingresa al menos una unidad para poder continuar.";
                return;
            }
            if (cantidad > LineaSeleccionada.Pendiente)
            {
                MensajeError = $"Solo hay {LineaSeleccionada.Pendiente} unidades pendientes.";
                return;
            }
            if (FechaDevolucion == null)
            {
                MensajeError = "Seleccione la fecha de devolución.";
                return;
            }

            var respuesta = MessageBox.Show($"¿Registrar la devolución de {cantidad} x {LineaSeleccionada.Codigo}?\n{Desglose}",
                "Confirmar devolución", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            try
            {
                var recargo = await _devolucionService.RegistrarAsync(new CrearDevolucionDto()
                {
                    AlquilerId = AlquilerSeleccionado.Id,
                    AlquilerDetalleId = LineaSeleccionada.Id,
                    Cantidad = cantidad,
                    FechaDevolucion = FechaDevolucion.Value
                });

                int quedan = LineaSeleccionada.Pendiente - cantidad;
                await CargarDatos();
                StatusMessage = $"Devolución registrada. Recargo: L {recargo:N2}. Quedan {quedan} pendientes de ese equipo.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        //Metodos privados

        private void CalcularDesglose()
        {
            if (AlquilerSeleccionado == null || LineaSeleccionada == null || FechaDevolucion == null)
            {
                Desglose = string.Empty;
                return;
            }
            if (!int.TryParse(CantidadTexto, out int cantidad) || cantidad <= 0)
            {
                Desglose = string.Empty;
                return;
            }

            int dias = DevolucionService.CalcularDiasRetraso(AlquilerSeleccionado.FechaDevolucionPrevista, FechaDevolucion.Value);
            decimal recargo = DevolucionService.CalcularRecargo(dias, LineaSeleccionada.TarifaDiaria, cantidad);

            if (dias == 0)
                Desglose = "Se devolvió a tiempo, sin pagar extra.";
            else
                Desglose = $"Retraso: {dias} días x 20% x L {LineaSeleccionada.TarifaDiaria:N2} x {cantidad} unidades = L {recargo:N2}";
        }

        private void MostrarError(Exception ex)
        {
            if (ex is DbUpdateException)
                MessageBox.Show("No se pudo guardar en la base de datos. No se guardó ningún cambio.", "Error");
            else
                MessageBox.Show(ex.Message, "Error");
            StatusMessage = "Ocurrió un error.";
        }
    }
}
