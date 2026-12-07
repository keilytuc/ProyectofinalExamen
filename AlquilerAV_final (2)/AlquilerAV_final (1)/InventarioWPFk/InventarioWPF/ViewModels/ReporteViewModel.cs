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
    public partial class ReporteViewModel : ObservableObject
    {
        //Variables

        private readonly IAlquilerService _alquilerService;
        private readonly IPdfService _pdfService;
        private readonly IExcelService _excelService;
        private readonly IArchivoDialogoService _archivoDialogoService;

        public ObservableCollection<AlquilerDto> Alquileres { get; } = new();

        //Propiedades

        [ObservableProperty]
        private DateTime? _desde = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        [ObservableProperty]
        private DateTime? _hasta = DateTime.Today;

        [ObservableProperty]
        private string _totales = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        //Constructor

        public ReporteViewModel(IAlquilerService alquilerService, IPdfService pdfService, IExcelService excelService, IArchivoDialogoService dialogos)
        {
            _alquilerService = alquilerService;
            _pdfService = pdfService;
            _excelService = excelService;
            _archivoDialogoService = dialogos;
        }

        //Metodos publicos

        [RelayCommand]
        public async Task Consultar()
        {
            if (Desde == null || Hasta == null)
            {
                StatusMessage = "Seleccione las dos fechas.";
                return;
            }
            try
            {
                Alquileres.Clear();
                foreach (var a in await _alquilerService.ListarPorFechasAsync(Desde.Value, Hasta.Value))
                    Alquileres.Add(a);

                Totales = $"Alquileres: {Alquileres.Count}   Importe: L {Alquileres.Sum(a => a.TotalBase):N2}   " +
                          $"Recargos: L {Alquileres.Sum(a => a.TotalRecargos):N2}   Total: L {Alquileres.Sum(a => a.Total):N2}";
                StatusMessage = Alquileres.Count == 0 ? "No hay alquileres en ese período." : "Listo.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        [RelayCommand]
        private async Task GenerarPdf()
        {
            await Consultar();
            if (Desde == null || Hasta == null) return;

            var ruta = _archivoDialogoService.PedirArchivoGuardar("PDF (*.pdf)|*.pdf", $"Reporte_{Desde:yyyyMMdd}_{Hasta:yyyyMMdd}.pdf");
            if (ruta is null) return;
            try
            {
                await _pdfService.GenerarReporteIngresosAsync(Desde.Value, Hasta.Value, Alquileres.ToList(), ruta);
                _archivoDialogoService.AbrirArchivo(ruta);
                StatusMessage = "Reporte generado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        [RelayCommand]
        private async Task ExportarExcel()
        {
            var ruta = _archivoDialogoService.PedirArchivoGuardar("Excel (*.xlsx)|*.xlsx", "ReporteAlquileres.xlsx");
            if (ruta is null) return;
            try
            {
                await _excelService.ExportarAlquileresAsync(Alquileres, ruta);
                StatusMessage = "Exportado a Excel.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}
