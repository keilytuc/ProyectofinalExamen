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
    public partial class ClienteViewModel : ObservableObject
    {
        //Variables

        private readonly IClienteService _clienteService;
        private readonly IAlquilerService _alquilerService;
        private List<ClienteDto> _todos = new();

        public ObservableCollection<ClienteDto> Clientes { get; } = new();
        public ObservableCollection<AlquilerDto> AlquileresCliente { get; } = new();

        //Propiedades

        [ObservableProperty]
        private string _nombre = string.Empty;

        [ObservableProperty]
        private string _identificacion = string.Empty;

        [ObservableProperty]
        private string _telefono = string.Empty;

        [ObservableProperty]
        private string _correo = string.Empty;

        [ObservableProperty]
        private string _direccion = string.Empty;

        [ObservableProperty]
        private bool _activo = true;

        [ObservableProperty]
        private string _busqueda = string.Empty;

        [ObservableProperty]
        private string _mensajeError = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _noHayClientes;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ActualizarCommand))]
        [NotifyCanExecuteChangedFor(nameof(EliminarCommand))]
        private ClienteDto? _selectedCliente;

        // Constructor

        public ClienteViewModel(IClienteService clienteService, IAlquilerService alquilerService)
        {
            _clienteService = clienteService;
            _alquilerService = alquilerService;
        }

        //Metodos publicos

        public async Task CargarDatos()
        {
            try
            {
                StatusMessage = "Cargando...";
                _todos = (await _clienteService.ListarAsync()).ToList();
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
            SelectedCliente = null;
            Nombre = string.Empty;
            Identificacion = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Direccion = string.Empty;
            Activo = true;
            MensajeError = string.Empty;
            AlquileresCliente.Clear();
        }

        [RelayCommand]
        private async Task Agregar()
        {
            if (!ValidarFormulario()) return;
            try
            {
                await _clienteService.CrearAsync(new CrearClienteDto()
                {
                    Nombre = Nombre,
                    Identificacion = Identificacion,
                    Telefono = Telefono,
                    Correo = Correo,
                    Direccion = Direccion
                });
                Limpiar();
                await CargarDatos();
                StatusMessage = "Cliente agregado.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand(CanExecute = nameof(CanActualizar))]
        private async Task Actualizar()
        {
            if (SelectedCliente == null) return;
            if (!ValidarFormulario()) return;
            try
            {
                await _clienteService.ActualizarAsync(new ActualizarClienteDto()
                {
                    Id = SelectedCliente.Id,
                    Nombre = Nombre,
                    Identificacion = Identificacion,
                    Telefono = Telefono,
                    Correo = Correo,
                    Direccion = Direccion,
                    Activo = Activo
                });
                Limpiar();
                await CargarDatos();
                StatusMessage = "Cliente actualizado.";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        [RelayCommand(CanExecute = nameof(CanEliminar))]
        private async Task Eliminar()
        {
            if (SelectedCliente == null) return;
            var porEliminar = SelectedCliente;

            var respuesta = MessageBox.Show($"¿Eliminar a {porEliminar.Nombre}?\nSi tiene alquileres solo se desactiva.",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            try
            {
                var mensaje = await _clienteService.EliminarAsync(porEliminar.Id);
                Limpiar();
                await CargarDatos();
                StatusMessage = mensaje;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        partial void OnSelectedClienteChanged(ClienteDto? value)
        {
            if (value == null) return;
            Nombre = value.Nombre;
            Identificacion = value.Identificacion ?? "";
            Telefono = value.Telefono;
            Correo = value.Correo ?? "";
            Direccion = value.Direccion ?? "";
            Activo = value.Activo;
            MensajeError = string.Empty;
            _ = CargarAlquileresCliente(value.Id);
        }

        partial void OnBusquedaChanged(string value)
        {
            Filtrar();
        }

        //metodos privados

        private async Task CargarAlquileresCliente(int clienteId)
        {
            try
            {
                AlquileresCliente.Clear();
                foreach (var a in await _alquilerService.ListarPorClienteAsync(clienteId))
                    AlquileresCliente.Add(a);
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private bool ValidarFormulario()
        {
            MensajeError = string.Empty;
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                MensajeError = "El nombre es obligatorio.";
                return false;
            }
            if (Telefono.Replace("-", "").Trim().Length != 8)
            {
                MensajeError = "El teléfono debe tener 8 dígitos.";
                return false;
            }
            return true;
        }

        private void Filtrar()
        {
            Clientes.Clear();
            var texto = Busqueda.Trim().ToLower();
            foreach (var c in _todos)
            {
                if (texto == "" || c.Nombre.ToLower().Contains(texto) || (c.Identificacion ?? "").Contains(texto) || c.Telefono.Contains(texto))
                    Clientes.Add(c);
            }
            NoHayClientes = Clientes.Count == 0;
        }

        private void MostrarError(Exception ex)
        {
            if (ex is DbUpdateException)
                MessageBox.Show("No se pudo guardar en la base de datos. No se guardó ningún cambio.", "Error");
            else
                MessageBox.Show(ex.Message, "Error");
            StatusMessage = "Ocurrió un error.";
        }

        private bool CanActualizar() => SelectedCliente != null;
        private bool CanEliminar() => SelectedCliente != null;
    }
}
