using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioWPF.DTO;
using InventarioWPF.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace InventarioWPF.ViewModels
{
    public partial class ConsultaViewModel : ObservableObject
    {
        //Variables

        private readonly IAlquilerService _alquilerService;
        private readonly IEquipoService _equipoService;
        private readonly IPdfService _pdfService;
        private readonly IExcelService _excelService;
        private readonly IArchivoDialogoService _archivoDialogoService;
        private List<AlquilerDto> _todos = new();

        public ObservableCollection<AlquilerDto> Alquileres { get; } = new();
        public ObservableCollection<AlquilerDetalleDto> Detalles { get; } = new();
        public ObservableCollection<EquipoDto> Disponibilidad { get; } = new();
        public List<string> Estados { get; } = new() { "Todos", "Activo", "Vencido", "Cerrado" };

        //Propiedades

        [ObservableProperty]
        private string _estadoFiltro = "Todos";

        [ObservableProperty]
        private string _busqueda = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _noHayAlquileres;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerarComprobanteCommand))]
        private AlquilerDto? _alquilerSeleccionado;

        // Constructor

        public ConsultaViewModel(IAlquilerService alquilerService, IEquipoService equipoService, IPdfService pdfService,
            IExcelService excelService, IArchivoDialogoService dialogos)
        {
            _alquilerService = alquilerService;
            _equipoService = equipoService;
            _pdfService = pdfService;
            _excelService = excelService;
            _archivoDialogoService = dialogos;
        }

        //Metodos publicos

        [RelayCommand]
        public async Task CargarDatos()
        {
            try
            {
                StatusMessage = "Cargando...";
                _todos = (await _alquilerService.ListarAsync()).ToList();
                Filtrar();

                Disponibilidad.Clear();
                foreach (var e in await _equipoService.ListarAsync())
                {
                    if (e.Activo) Disponibilidad.Add(e);
                }
                StatusMessage = "Listo.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        partial void OnEstadoFiltroChanged(string value)
        {
            Filtrar();
        }

        partial void OnBusquedaChanged(string value)
        {
            Filtrar();
        }

        partial void OnAlquilerSeleccionadoChanged(AlquilerDto? value)
        {
            Detalles.Clear();
            if (value == null) return;
            foreach (var d in value.Detalles) Detalles.Add(d);
        }

        [RelayCommand(CanExecute = nameof(CanGenerarComprobante))]
        private async Task GenerarComprobante()
        {
            if (AlquilerSeleccionado == null) return;
            var ruta = _archivoDialogoService.PedirArchivoGuardar("PDF (*.pdf)|*.pdf", $"Comprobante_{AlquilerSeleccionado.Id}.pdf");
            if (ruta is null) return;
            try
            {
                var alquiler = await _alquilerService.ObtenerAsync(AlquilerSeleccionado.Id);
                if (alquiler == null) return;
                await _pdfService.GenerarComprobanteAsync(alquiler, ruta);
                _archivoDialogoService.AbrirArchivo(ruta);
                StatusMessage = "Comprobante generado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        [RelayCommand]
        private async Task ExportarExcel()
        {
            var ruta = _archivoDialogoService.PedirArchivoGuardar("Excel (*.xlsx)|*.xlsx", "Alquileres.xlsx");
            if (ruta is null) return;
            try
            {
                await _excelService.ExportarAlquileresAsync(Alquileres, ruta);
                StatusMessage = "Alquileres exportados.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        //Metodos privados

        private void Filtrar()
        {
            Alquileres.Clear();
            var texto = Busqueda.Trim().ToLower();
            foreach (var a in _todos)
            {
                if (EstadoFiltro != "Todos" && a.Estado != EstadoFiltro) continue;
                if (texto != "" && !a.Cliente.ToLower().Contains(texto) && a.Id.ToString() != texto) continue;
                Alquileres.Add(a);
            }
            NoHayAlquileres = Alquileres.Count == 0;
        }

        private bool CanGenerarComprobante() => AlquilerSeleccionado != null;
    }
}
