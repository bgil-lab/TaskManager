using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Entity;
using TaskManager.Domain.Interface;

namespace TaskManager.Infrastructure.Repository
{
    public class UserRepository: IUserRepository
    {
        #region Definicion

        /// <summary>
        ///  contexto de aplicacion
        /// </summary>
        private readonly AppDbContext _context;
        #endregion
        #region Metodos Principales
        /// <summary>
        ///  Construtor configuracion de connexion
        /// </summary>
        /// <param name="context">Contexto de base</param>
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        #endregion
        #region Metodos Generales

        /// <summary>
        /// Metodo traer pasa por id 
        /// </summary>
        /// <param name="id">Identificacion de tarea</param>
        public async Task<UserEntity?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        /// <summary>
        /// Metodo para consultar todas las tareas 
        /// </summary>
        public async Task<List<UserEntity>> GetAllAsync()
        {
            // Usa el DbSet<TaskEntity> para consultar la base de datos
            return await _context.Users.ToListAsync();
        }

        /// <summary>
        /// Metodo crear tareas 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        public void Add(UserEntity task)
        {
            // Marca la entidad como 'Added' en el contexto de EF Core
            _context.Users.Add(task);

            // NOTA: Los cambios NO se guardan inmediatamente aquí.
            // Esperan a que se llame a SaveChangesAsync().
        }

        /// <summary>
        /// Metodo crear tareas y guarda directo
        /// </summary>
        /// <param name="data">Tarea nueva</param>
        public async Task AddAsync(UserEntity data)
        {
            _context.Users.Add(data);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Metodo crear tareas 
        /// </summary>
        /// <param name="data">Tarea nueva</param>
        public void Update(UserEntity data)
        {
            _context.Users.Update(data);
        }

        /// <summary>
        /// Metodo elinar tarea 
        /// </summary>
        /// <param name="data">Tarea nueva</param>
        public void Delete(UserEntity data)
        {
            _context.Users.Remove(data);
        }

        /// <summary>
        /// Metodo actulizacion tareas y guarda directo
        /// </summary>
        /// <param name="data">Tarea nueva</param>
        public async Task UpdateAsync(UserEntity data)
        {
            _context.Users.Update(data);
            await _context.SaveChangesAsync();
        }


        /// <summary>
        /// Guardar todos los cambios pendientes (ADD, UPDATE, DELETE) a la base de datos
        /// </summary>
        public Task<int> SaveChangesAsync()
        {
            // Ejecuta la unidad de trabajo (Unit of Work)
            return _context.SaveChangesAsync();
        }
        #endregion

    }
}
