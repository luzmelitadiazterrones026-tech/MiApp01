using Aplicacion.Interfaces;
using Infraestructura.Data;
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Infraestructura.Repositorio
{
    public class RepositorioSQLite<T> : IRepository<T> where T : class, new()
    {
        private readonly SQLiteAsyncConnection _conexion;

        public RepositorioSQLite(AppDbContext dbcontext)
        {
            _conexion = dbcontext.Conexion;
        }
        public async Task AddAsync(T entity)
        {
            await _conexion.InsertAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            //Buscar el valor del id
            var encontrado=GetByIdAsync(id);
        
            // si existe, se elimina de la tabla
            if (encontrado != null )
                {
                await _conexion.DeleteAsync(encontrado);
            }
            
        }
        //Listar todos los valores de la tabla
    

        public async Task<List<T>> GetAllAsync()
        {
            return await _conexion.Table<T>().ToListAsync();
        }
        //Obtener un valor por su id
        public async Task<T> GetByIdAsync(int id)
        {
           return await _conexion.FindAsync<T>(id);
        }

        // Actualizar un valor de la tabla
        public async Task UpdateAsync(T entity)
        {
            await _conexion.UpdateAsync(entity);
        }
    }
}
