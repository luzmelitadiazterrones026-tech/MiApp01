using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio.Entidad
{
    [Table("Mesas")]
    public class Mesa
    {
        [PrimaryKey, AutoIncrement]
        public int IdMesa { get; set; }

        [NotNull]
        public int NumeroMesa { get; set; }

        [NotNull]
        public int Capacidad { get; set; }

        [NotNull]
        public int IdEstadoMesa { get; set; }

        // Ambiente
        [NotNull]
        public int IdAmbiente { get; set; }

        public Mesa() { }

        public Mesa(int numeroMesa, int capacidad, int estadoId, int ambienteId)
        {
            NumeroMesa = numeroMesa;
            Capacidad = capacidad;
            IdEstadoMesa = estadoId;
            IdAmbiente = ambienteId;
        }
    }
}