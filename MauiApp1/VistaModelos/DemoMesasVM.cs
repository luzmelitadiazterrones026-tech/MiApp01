using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Aplicacion.CasoDeUso;
using Aplicacion.DTOs;


namespace MauiApp1.VistaModelos
{
    public partial class DemoMesasVM : ObservableObject
    {
        //Enlace con el caso de uso obtenerMesasCU
        private readonly ObtenerMesasCU _obtenerMesasCU;

        [ObservableProperty]
        private ObservableCollection<string> listaDeMesas = new();

        [RelayCommand]
        private void CargarMesas()
        {
            ListaDeMesas = new ObservableCollection<string>
            {
                "Mesa #1 - Capacidad 2 - Libre",
                "Mesa #2 - Capacidad 4 - Ocupado",
                "Mesa #3 - Capacidad 6 - Reservada"
            };
        }


        [ObservableProperty]
        private ObservableCollection<MesaDto> listaDeMesasDTO = new();

        [RelayCommand]
        private async Task CargarMesasDTO()
        {
            //ListaDeMesasDTO = new ObservableCollection<MesaDto>
            //{
            //    new MesaDto { IdMesa=1, NumeroMesa=1, Capacidad=4, EstadoId=1, EstadoMesa="Libre", NombreColor="Green" },
            //    new MesaDto { IdMesa=2, NumeroMesa=2, Capacidad=6, EstadoId=2, EstadoMesa="Ocupado", NombreColor="Red" },
            //    new MesaDto { IdMesa=3, NumeroMesa=3, Capacidad=2, EstadoId=3, EstadoMesa="Reservado", NombreColor="Orange" }

            //};
           var listaValores = await _obtenerMesasCU.EjecutarAsync();
            ListaDeMesasDTO = new ObservableCollection<MesaDto>(listaValores);
        }

        public DemoMesasVM(ObtenerMesasCU obtenerMesasCU)
        {
            _obtenerMesasCU = obtenerMesasCU;
            ListaDeMesas = new ObservableCollection<string>();

        }
        
    }
}