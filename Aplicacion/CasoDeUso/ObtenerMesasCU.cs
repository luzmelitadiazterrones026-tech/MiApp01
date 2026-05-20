using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Dominio.Entidad;
using System;
using System.Collections.Generic;
using System.Text;
using Aplicacion.Mappings;

namespace Aplicacion.CasoDeUso
{
    public class ObtenerMesasCU
    {
       
        //1.Inyeccion de dependencias del repositorio de mesas
        private readonly IRepository<Mesa> _mesaRepository;

        //2.Constructor que recibe el repositorio de mesa a travez de la 
        public ObtenerMesasCU(IRepository<Mesa> mesaRepository)
        {
            _mesaRepository = mesaRepository;

        }
        //3.Metodo que obtiene todas las mesas utilizando el repositorio
        public async Task<List<MesaDto>> EjecutarAsync()
        {
            //4.Obtener todas las mesas desde el repositorio
            var mesas = await _mesaRepository.GetAllAsync();

            //5.Mapear las entidades de mesa a DTos de mesa
            return mesas.ToDtoList();

        }

        
    }
}
