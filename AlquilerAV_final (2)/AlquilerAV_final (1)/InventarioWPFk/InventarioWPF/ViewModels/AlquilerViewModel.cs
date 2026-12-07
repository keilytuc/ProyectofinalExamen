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
    public partial class AlquilerViewModel : ObservableObject
    {
        //Variables

        private readonly IAlquilerService _alquilerService;
        private readonly IEquipoService _equipoService;
        private readonly IClienteService _clienteService;
        private readonly IPdfService _pdfService;
        private readonly IArchivoDialogoService _archivoDialogoService;
        private List<EquipoDto> _todosEquipos = new();

        public ObservableCollection<ClienteDto> Clientes { get; } = new();
        public ObservableCollection<EquipoDto> Equipos { get; } = new();
        public ObservableCollection<LineaAlquilerDto> Lineas { get; } = new();

        //Propiedades

        [ObservableProperty]
        private ClienteDto? _clienteSeleccionado;

        [ObservableProperty]
        private DateTime? _fechaEntrega = DateTime.Today;

        [ObservableProperty]
        private DateTime? _fechaDevolucion = DateTime.Today.AddDays(1);

        [ObservableProperty]
        private EquipoDto? _equipoSeleccionado;

        [ObservableProperty]
        private LineaAlquilerDto? _lineaSeleccionada;

        [ObservableProperty]
        private string _cantidadTexto = "1";

        [ObservableProperty]
        private string _busqueda = string.Empty;

        [ObservableProperty]
        private string _observaciones = string.Empty;

        [ObservableProperty]
        private decimal _total;

        [ObservableProperty]
        private string _diasTexto = "Se cobra como mínimo un día de alquiler";

        [ObservableProperty]
        private string _mensajeError = string.Empty;

        [ObservableProperty]
        private string _errorFechas = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _noHayLineas = true;

        //Constructor

        public AlquilerViewModel(IAlquilerService alquilerService, IEquipoService equipoService, IClienteService clienteService,
            IPdfService pdfService, IArchivoDialogoService dialogos)
        {
            _alquilerService = alquilerService;
            _equipoService = equipoService;
            _clienteService = clienteService;
            _pdfService = pdfService;
            _archivoDialogoService = dialogos;
        }

        //Metodos publicos

        public async Task CargarDatos()
        {
            try
            {
                StatusMessage = "Cargando...";
                int? clienteId = ClienteSeleccionado?.Id;

                Clientes.Clear();
                foreach (var c in await _clienteService.ListarAsync())
                {
                    if (c.Activo) Clientes.Add(c); // Solo se muestran los clientes habilitados
                }
                ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == clienteId);

                // Solo se permiten equipos que estén en condiciones de uso
                _todosEquipos = (await _equipoService.ListarAsync())
                    .Where(e => e.Activo && e.Estado == "Operativo").ToList();
                FiltrarEquipos();
                StatusMessage = "Listo.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand]
        private void AgregarLinea()
        {
            MensajeError = string.Empty;
            if (EquipoSeleccionado == null)
            {
                MensajeError = "Escoja el equipo que necesita.";
                return;
            }
            if (!int.TryParse(CantidadTexto, out int cantidad) || cantidad <= 0)
            {
                MensajeError = "Solo se permiten cantidades completas, mayores que cero.";
                return;
            }

            // Si el equipo ya está agregado, solo se aumenta la cantidad en esa misma fila
            var existente = Lineas.FirstOrDefault(l => l.EquipoId == EquipoSeleccionado.Id);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                StatusMessage = $"{existente.Codigo} Como el equipo ya estaba agregado, se actualizó la cantidad.";
            }
            else
            {
                Lineas.Add(new LineaAlquilerDto()
                {
                    EquipoId = EquipoSeleccionado.Id,
                    Codigo = EquipoSeleccionado.Codigo,
                    Nombre = EquipoSeleccionado.Nombre,
                    Cantidad = cantidad,
                    Disponible = EquipoSeleccionado.CantidadDisponible,
                    TarifaDiaria = EquipoSeleccionado.TarifaDiaria
                });
            }

            var linea = Lineas.First(l => l.EquipoId == EquipoSeleccionado.Id);
            if (linea.Cantidad > linea.Disponible)
                MensajeError = $"Atención: de {linea.Codigo} solo hay {linea.Disponible} disponibles. El alquiler será rechazado.";

            CantidadTexto = "1";
            Recalcular();
        }

        [RelayCommand]
        private void QuitarLinea()
        {
            if (LineaSeleccionada == null) return;
            Lineas.Remove(LineaSeleccionada);
            Recalcular();
        }

        [RelayCommand]
        private async Task Confirmar()
        {
            MensajeError = string.Empty;
            if (ClienteSeleccionado == null)
            {
                MensajeError = "Seleccione un cliente.";
                return;
            }
            if (FechaEntrega == null || FechaDevolucion == null)
            {
                MensajeError = "Seleccione las fechas.";
                return;
            }
            if (Lineas.Count == 0)
            {
                MensajeError = "Agregue al menos un equipo.";
                return;
            }

            var respuesta = MessageBox.Show($"¿Confirmar el alquiler para {ClienteSeleccionado.Nombre} por L {Total:N2}?",
                "Confirmar alquiler", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            var dto = new CrearAlquilerDto()
            {
                ClienteId = ClienteSeleccionado.Id,
                FechaEntrega = FechaEntrega.Value,
                FechaDevolucionPrevista = FechaDevolucion.Value,
                Observaciones = Observaciones,
                Lineas = Lineas.ToList()
            };

            int numero;
            try
            {
                numero = await _alquilerService.ConfirmarAsync(dto);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
                await CargarDatos(); // Se actualiza la disponibilidad.
                return;
            }

            Limpiar();
            await CargarDatos();
            StatusMessage = $"Alquiler No. {numero} guardado.";

            var pdf = MessageBox.Show($"Alquiler No. {numero} guardado.\n¿Desea generar el comprobante en PDF?",
                "Alquiler", MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (pdf == MessageBoxResult.Yes)
                await GenerarComprobante(numero);
        }

        [RelayCommand]
        private void Limpiar()
        {
            Lineas.Clear();
            Observaciones = string.Empty;
            CantidadTexto = "1";
            MensajeError = string.Empty;
            FechaEntrega = DateTime.Today;
            FechaDevolucion = DateTime.Today.AddDays(1);
            Recalcular();
        }

        partial void OnFechaEntregaChanged(DateTime? value)
        {
            Recalcular();
        }

        partial void OnFechaDevolucionChanged(DateTime? value)
        {
            Recalcular();
        }

        partial void OnBusquedaChanged(string value)
        {
            FiltrarEquipos();
        }

        //Metodos privados

        private void Recalcular()
        {
            int dias = 1;
            ErrorFechas = string.Empty;
            if (FechaEntrega != null && FechaDevolucion != null)
            {
                if (FechaEntrega.Value.Date > FechaDevolucion.Value.Date)
                    ErrorFechas = "La fecha de entrega debe ser menor o igual a la de devolución.";
                dias = AlquilerService.CalcularDias(FechaEntrega.Value, FechaDevolucion.Value);
            }
            DiasTexto = $"Días facturables: {dias}";

            // Se refresca la lista para mostrar los subtotales con los valores actualizados
            var copia = Lineas.ToList();
            Lineas.Clear();
            foreach (var l in copia)
            {
                l.Subtotal = AlquilerService.CalcularSubtotal(dias, l.TarifaDiaria, l.Cantidad);
                Lineas.Add(l);
            }

            Total = Lineas.Sum(l => l.Subtotal);
            NoHayLineas = Lineas.Count == 0;
        }

        private void FiltrarEquipos()
        {
            Equipos.Clear();
            var texto = Busqueda.Trim().ToLower();
            foreach (var e in _todosEquipos)
            {
                if (texto == "" || e.Codigo.ToLower().Contains(texto) || e.Nombre.ToLower().Contains(texto))
                    Equipos.Add(e);
            }
        }

        private async Task GenerarComprobante(int numero)
        {
            var ruta = _archivoDialogoService.PedirArchivoGuardar("PDF (*.pdf)|*.pdf", $"Comprobante_{numero}.pdf");
            if (ruta is null) return;
            try
            {
                var alquiler = await _alquilerService.ObtenerAsync(numero);
                if (alquiler == null) return;
                await _pdfService.GenerarComprobanteAsync(alquiler, ruta);
                _archivoDialogoService.AbrirArchivo(ruta);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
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
