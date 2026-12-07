using CommunityToolkit.Mvvm.ComponentModel;
using InventarioWPF.DTO;
using InventarioWPF.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace InventarioWPF.ViewModels
{
    public partial class InicioViewModel : ObservableObject
    {
        //Variables

        private readonly IAlquilerService _alquilerService;
        private readonly IEquipoService _equipoService;

        public ObservableCollection<AlquilerDto> Vencidos { get; } = new();

        //Propiedades

        [ObservableProperty]
        private int _alquileresActivos;

        [ObservableProperty]
        private int _alquileresVencidos;

        [ObservableProperty]
        private int _equiposAgotados;

        [ObservableProperty]
        private int _equiposDanados;

        [ObservableProperty]
        private decimal _ingresosMes;

        [ObservableProperty]
        private bool _noHayVencidos;

        //Constructor

        public InicioViewModel(IAlquilerService alquilerService, IEquipoService equipoService)
        {
            _alquilerService = alquilerService;
            _equipoService = equipoService;
        }

        //Metodos publicos

        public async Task CargarDatos()
        {
            try
            {
                var alquileres = await _alquilerService.ListarAsync();
                var equipos = await _equipoService.ListarAsync();

                AlquileresActivos = alquileres.Count(a => a.Estado != "Cerrado");
                AlquileresVencidos = alquileres.Count(a => a.Estado == "Vencido");
                EquiposAgotados = equipos.Count(e => e.Activo && e.CantidadTotal > 0 && e.CantidadDisponible == 0);
                EquiposDanados = equipos.Count(e => e.Activo && e.Estado != "Operativo");
                IngresosMes = alquileres
                    .Where(a => a.FechaEntrega.Month == DateTime.Today.Month && a.FechaEntrega.Year == DateTime.Today.Year)
                    .Sum(a => a.Total);

                Vencidos.Clear();
                foreach (var a in alquileres.Where(a => a.Estado == "Vencido"))
                    Vencidos.Add(a);
                NoHayVencidos = Vencidos.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}
