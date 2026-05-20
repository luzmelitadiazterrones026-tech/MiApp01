using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio.Entidad
{
    public class Ambiente
    {
        public int IdAmbiente { get; set; }
        public string NombreAmbiente { get; set; }
        public int CapacidadTotal { get; set; }

        // Constructor de la clase Ambiente
        public Ambiente()
        {
        }

        public Ambiente(int id, string nombre, int capacidad)
        {
            // Validar valores
            if (id <= 0)
                throw new ArgumentException("El id debe ser > 0");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del ambiente no puede estar vacío");

            if (capacidad <= 0)
                throw new ArgumentException("La capacidad debe ser > 0");

            // Asignar valores
            IdAmbiente = id;
            NombreAmbiente = nombre;
            CapacidadTotal = capacidad;
        }
    }
}