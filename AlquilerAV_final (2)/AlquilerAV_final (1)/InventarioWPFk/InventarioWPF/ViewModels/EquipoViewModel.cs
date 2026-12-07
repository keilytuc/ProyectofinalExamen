using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioWPF.DTO;
using InventarioWPF.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;

namespace InventarioWPF.ViewModels
{
    public partial class EquipoViewModel : ObservableObject
    {
        //Variables

        private readonly IEquipoService _equipoService;
        private readonly IExcelService _excelService;
        private readonly IArchivoDialogoService _archivoDialogoService;
        private List<EquipoDto> _todos = new();

        public ObservableCollection<EquipoDto> Equipos { get; } = new();
        public ObservableCollection<CategoriaDto> Categorias { get; } = new();
        public ObservableCollection<ImportacionEquipoDto> FilasImportacion { get; } = new();
        public List<string> Estados { get; } = new() { "Operativo", "En mantenimiento", "Dañado" };

        //Propiedades

        [ObservableProperty]
        private string _codigo = string.Empty;

        [ObservableProperty]
        private string _nombre = string.Empty;

        [ObservableProperty]
        private CategoriaDto? _categoriaSeleccionada;

        [ObservableProperty]
        private string _tarifaTexto = string.Empty;

        [ObservableProperty]
        private string _cantidadTexto = string.Empty;

        [ObservableProperty]
        private string _estadoSeleccionado = "Operativo";

        [ObservableProperty]
        private bool _activo = true;

        [ObservableProperty]
        private string _busqueda = string.Empty;

        [ObservableProperty]
        private string _mensajeError = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _noHayEquipos;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ActualizarCommand))]
        [NotifyCanExecuteChangedFor(nameof(EliminarCommand))]
        private EquipoDto? _selectedEquipo;

        //Constructor

        public EquipoViewModel(IEquipoService equipoService, IExcelService excel, IArchivoDialogoService dialogos)
        {
            _equipoService = equipoService;
            _excelService = excel;
            _archivoDialogoService = dialogos;
        }

        //Metodos publicos

        public async Task CargarDatos()
        {
            try
            {
                StatusMessage = "Cargando...";
                if (Categorias.Count == 0)
                {
                    foreach (var c in await _equipoService.ListarCategoriasAsync())
                        Categorias.Add(c);
                }
                _todos = (await _equipoService.ListarAsync()).ToList();
                Filtrar();
                StatusMessage = "Listo.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            SelectedEquipo = null;
            Codigo = string.Empty;
            Nombre = string.Empty;
            CategoriaSeleccionada = null;
            TarifaTexto = string.Empty;
            CantidadTexto = string.Empty;
            EstadoSeleccionado = "Operativo";
            Activo = true;
            MensajeError = string.Empty;
        }

        [RelayCommand]
        private async Task Agregar()
        {
            if (!TryLeerFormulario(out decimal tarifa, out int cantidad)) return;

            try
            {
                var nuevo = new CrearEquipoDto()
                {
                    Codigo = Codigo,
                    Nombre = Nombre,
                    CategoriaId = CategoriaSeleccionada!.Id,
                    TarifaDiaria = tarifa,
                    CantidadTotal = cantidad,
                    Estado = EstadoSeleccionado
                };
                await _equipoService.CrearAsync(nuevo);

                Limpiar();
                await CargarDatos();
                StatusMessage = "Equipo agregado.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand(CanExecute = nameof(CanActualizar))]
        private async Task Actualizar()
        {
            if (SelectedEquipo == null) return;
            if (!TryLeerFormulario(out decimal tarifa, out int cantidad)) return;

            try
            {
                await _equipoService.ActualizarAsync(new ActualizarEquipoDto()
                {
                    Id = SelectedEquipo.Id,
                    Codigo = Codigo,
                    Nombre = Nombre,
                    CategoriaId = CategoriaSeleccionada!.Id,
                    TarifaDiaria = tarifa,
                    CantidadTotal = cantidad,
                    Estado = EstadoSeleccionado,
                    Activo = Activo
                });

                Limpiar();
                await CargarDatos();
                StatusMessage = "Equipo actualizado.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand(CanExecute = nameof(CanEliminar))]
        private async Task Eliminar()
        {
            if (SelectedEquipo == null) return;
            var porEliminar = SelectedEquipo;

            var respuesta = MessageBox.Show($"¿Eliminar {porEliminar.Codigo} - {porEliminar.Nombre}?\nSi tiene alquileres solo se desactiva.",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            try
            {
                var mensaje = await _equipoService.EliminarAsync(porEliminar.Id);
                Limpiar();
                await CargarDatos();
                StatusMessage = mensaje;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        partial void OnSelectedEquipoChanged(EquipoDto? value)
        {
            if (value == null) return;
            Codigo = value.Codigo;
            Nombre = value.Nombre;
            CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == value.CategoriaId);
            TarifaTexto = value.TarifaDiaria.ToString(CultureInfo.CurrentCulture);
            CantidadTexto = value.CantidadTotal.ToString();
            EstadoSeleccionado = value.Estado;
            Activo = value.Activo;
            MensajeError = string.Empty;
        }

        partial void OnBusquedaChanged(string value)
        {
            Filtrar();
        }

        [RelayCommand]
        private async Task ImportarExcelAsync()
        {
            var ruta = _archivoDialogoService.PedirArchivoAbrir("Excel (*.xlsx)|*.xlsx");
            if (ruta is null) return;
            try
            {
                var filas = await _excelService.LeerEquiposAsync(ruta);
                await _equipoService.ValidarImportacionAsync(filas);
                FilasImportacion.Clear();
                foreach (var f in filas) FilasImportacion.Add(f);

                int validas = filas.Count(f => f.EsValida);
                StatusMessage = $"Filas leídas: {filas.Count}. Válidas: {validas}. Rechazadas: {filas.Count - validas}. Presione 'Confirmar importación' para guardar las válidas.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Importar Excel");
            }
        }

        [RelayCommand]
        private async Task ConfirmarImportacionAsync()
        {
            if (FilasImportacion.Count == 0)
            {
                StatusMessage = "Primero importe un archivo.";
                return;
            }
            try
            {
                int cantidad = await _equipoService.ImportarAsync(FilasImportacion.ToList());
                FilasImportacion.Clear();
                await CargarDatos();
                StatusMessage = $"Se importaron {cantidad} equipos.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand]
        private async Task ExportarExcelAsync()
        {
            var ruta = _archivoDialogoService.PedirArchivoGuardar("Excel (*.xlsx)|*.xlsx", "Equipos.xlsx");
            if (ruta is null) return;
            try
            {
                await _excelService.ExportarEquiposAsync(Equipos, ruta);
                StatusMessage = "Catálogo exportado.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand]
        private async Task DescargarPlantillaAsync()
        {
            var ruta = _archivoDialogoService.PedirArchivoGuardar("Excel (*.xlsx)|*.xlsx", "PlantillaEquipos.xlsx");
            if (ruta is null) return;
            try
            {
                await _excelService.CrearPlantillaAsync(ruta);
                StatusMessage = "Plantilla guardada.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        //Metodos privados

        private bool TryLeerFormulario(out decimal tarifa, out int cantidad)
        {
            tarifa = 0m;
            cantidad = 0;
            MensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(Codigo))
            {
                MensajeError = "El código es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                MensajeError = "El nombre es obligatorio.";
                return false;
            }
            if (CategoriaSeleccionada == null)
            {
                MensajeError = "Seleccione una categoría.";
                return false;
            }
            if (!decimal.TryParse(TarifaTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out tarifa) || tarifa <= 0)
            {
                MensajeError = "El precio debe ser mayor que cero.";
                return false;
            }
            if (!int.TryParse(CantidadTexto, NumberStyles.Integer, CultureInfo.CurrentCulture, out cantidad) || cantidad < 0)
            {
                MensajeError = "La cantidad no puede ser negativa ni tener decimales.";
                return false;
            }
            return true;
        }

        private void Filtrar()
        {
            Equipos.Clear();
            var texto = Busqueda.Trim().ToLower();
            foreach (var e in _todos)
            {
                if (texto == "" || e.Codigo.ToLower().Contains(texto) || e.Nombre.ToLower().Contains(texto) || e.Categoria.ToLower().Contains(texto))
                    Equipos.Add(e);
            }
            NoHayEquipos = Equipos.Count == 0;
        }

        private void MostrarError(Exception ex)
        {
            if (ex is DbUpdateException)
                MessageBox.Show("No se pudo guardar en la base de datos. No se guardó ningún cambio.", "Error");
            else
                MessageBox.Show(ex.Message, "Error");
            StatusMessage = "Ocurrió un error.";
        }

        private bool CanActualizar() => SelectedEquipo != null;
        private bool CanEliminar() => SelectedEquipo != null;
    }
}
