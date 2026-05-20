using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio.Entidad
{
    public class EstadoMesa
    {
        public int IdEstadoMesa { get; set; }
        public string NombreEstado { get; set; }
        public string ColorVisual { get; set; }

        public EstadoMesa(int id, string nombre, string colorVisual)
        {
            // Validación de valores
            if (id <= 0)
                throw new ArgumentException("El Id debe ser > 0");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío");

            if (string.IsNullOrWhiteSpace(colorVisual))
                throw new ArgumentException("El color no puede estar vacío");

            // Asignación de valores
            IdEstadoMesa = id;
            NombreEstado = nombre;
            ColorVisual = colorVisual;
        }
    }
}