using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Entity;

namespace TaskManager.Domain.Interface
{
    /// <summary>
    /// Interface para el manejo reportorio task 
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Metodo para consultar todas las tareas 
        /// </summary>
        Task<List<UserEntity>> GetAllAsync();

        /// <summary>
        /// Metodo traer pasa por id 
        /// </summary>
        /// <param name="id">Identificacion de tarea</param>
        Task<UserEntity?> GetByIdAsync(int id);

        /// <summary>
        /// Metodo crear tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Add(UserEntity task);

        /// <summary>
        /// Metodo actulizacion tareas y guarda directo
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        Task AddAsync(UserEntity task);

        /// <summary>
        /// Metodo actulizar tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Update(UserEntity task);

        /// <summary>
        /// Metodo actulizar tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Delete(UserEntity task);

        /// <summary>
        /// Metodo actulizacion tareas y guarda directo
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        Task UpdateAsync(UserEntity task);

        /// <summary>
        /// Guardar todos los cambios pendientes (ADD, UPDATE, DELETE) a la base de datos
        /// </summary>
        Task<int> SaveChangesAsync();
    }
}
