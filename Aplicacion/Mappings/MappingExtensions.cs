using Aplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Entidad;
using System.Linq;

namespace Aplicacion.Mappings
{
    public static class MappingExtensions
    {
        //Convertir Entidad a DTO
        public static MesaDto ToDto(this Mesa mesa)
        {
            return new MesaDto
            {
                IdMesa = mesa.IdMesa,
                NumeroMesa = mesa.NumeroMesa,
                Capacidad = mesa.Capacidad,

            };
        }

        //Convertir la lista de Entidades Mesa a Lista de MesaDto
        public static List<MesaDto> ToDtoList(this IEnumerable<Mesa> mesas)
        {
            //Select es un metodo de LINQ que proyecta cada elemento
            return mesas.Select(mesa => mesa.ToDto()).ToList();

        }
    }
}
