using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly InicioViewModel _inicioViewModel;
        private readonly EquipoViewModel _equipoViewModel;
        private readonly ClienteViewModel _clienteViewModel;
        private readonly AlquilerViewModel _alquilerViewModel;
        private readonly DevolucionViewModel _devolucionViewModel;
        private readonly ConsultaViewModel _consultaViewModel;
        private readonly ReporteViewModel _reporteViewModel;

        [ObservableProperty]
        private ObservableObject? vistaActual;

        public MainWindowViewModel(InicioViewModel inicioViewModel, EquipoViewModel equipoViewModel, ClienteViewModel clienteViewModel,
            AlquilerViewModel alquilerViewModel, DevolucionViewModel devolucionViewModel, ConsultaViewModel consultaViewModel,
            ReporteViewModel reporteViewModel)
        {
            _inicioViewModel = inicioViewModel;
            _equipoViewModel = equipoViewModel;
            _clienteViewModel = clienteViewModel;
            _alquilerViewModel = alquilerViewModel;
            _devolucionViewModel = devolucionViewModel;
            _consultaViewModel = consultaViewModel;
            _reporteViewModel = reporteViewModel;
            vistaActual = _inicioViewModel;
            _ = _inicioViewModel.CargarDatos();
        }

        // Cada vez que abrimos una pantalla, se cargan nuevamente sus datos

        [RelayCommand]
        private async Task IrInicio()
        {
            VistaActual = _inicioViewModel;
            await _inicioViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrEquipos()
        {
            VistaActual = _equipoViewModel;
            await _equipoViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrClientes()
        {
            VistaActual = _clienteViewModel;
            await _clienteViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrAlquiler()
        {
            VistaActual = _alquilerViewModel;
            await _alquilerViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrDevoluciones()
        {
            VistaActual = _devolucionViewModel;
            await _devolucionViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrConsultas()
        {
            VistaActual = _consultaViewModel;
            await _consultaViewModel.CargarDatos();
        }

        [RelayCommand]
        private async Task IrReportes()
        {
            VistaActual = _reporteViewModel;
            await _reporteViewModel.Consultar();
        }
    }
}
