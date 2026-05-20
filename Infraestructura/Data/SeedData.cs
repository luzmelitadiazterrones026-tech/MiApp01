using Dominio.Entidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructura.Data
{
    // Clase que permite cargar datos iniciales
    public static class SeedData
    {
        public static async Task InicializarDatos(AppDbContext dbContext)
        {
            var conexion = dbContext.Conexion;
            InicializarMesas(conexion);
        }

        private static async void InicializarMesas
            (SQLite.SQLiteAsyncConnection conexion)
        {
             var mesasExistentes = await conexion.Table<Mesa>().CountAsync();
            if(mesasExistentes == 0)
            {
                var mesas = new List<Mesa>
                {
                    new Mesa { NumeroMesa = 1, Capacidad = 4, IdEstadoMesa=1},
                    new Mesa { NumeroMesa = 2, Capacidad = 2, IdEstadoMesa=2},
                    new Mesa { NumeroMesa = 3, Capacidad = 6, IdEstadoMesa=3},
                    new Mesa { NumeroMesa = 4, Capacidad = 4, IdEstadoMesa=1},
                    new Mesa { NumeroMesa = 5, Capacidad = 2, IdEstadoMesa=2},
                };
                await conexion.InsertAllAsync(mesas); 
            }

        }
    }
}
