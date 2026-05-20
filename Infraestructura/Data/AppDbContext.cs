using Dominio.Entidad;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructura.Data
{
    public class AppDbContext
    {
        private readonly SQLiteAsyncConnection _conexion;
        public AppDbContext(string ruta)
        {
            _conexion = new SQLiteAsyncConnection(ruta);
            //IniciarTablas().Wait();
            
        }
        public async Task IniciarTablasAsync()
        {
            //Aca se crean las tablas de la base de datos
            await _conexion.CreateTableAsync<Mesa>();
        }
        public SQLiteAsyncConnection Conexion => _conexion;
    }
}
