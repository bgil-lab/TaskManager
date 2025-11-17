
using TaskManager.Domain.Entity;

namespace TaskManager.Domain.Interface
{
    /// <summary>
    /// Interface para el manejo reportorio task 
    /// </summary>
    public interface ITaskRepository
    {
        /// <summary>
        /// Metodo para consultar todas las tareas 
        /// </summary>
        Task<List<TaskEntity>> GetAllAsync();

        /// <summary>
        /// Metodo traer pasa por id 
        /// </summary>
        /// <param name="id">Identificacion de tarea</param>
        Task<TaskEntity?> GetByIdAsync(int id);

        /// <summary>
        /// Metodo crear tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Add(TaskEntity task);

        /// <summary>
        /// Metodo actulizacion tareas y guarda directo
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        Task AddAsync(TaskEntity task);

        /// <summary>
        /// Metodo actulizar tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Update(TaskEntity task);

        /// <summary>
        /// Metodo actulizar tarea 
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        void Delete(TaskEntity task);

        /// <summary>
        /// Metodo actulizacion tareas y guarda directo
        /// </summary>
        /// <param name="task">Tarea nueva</param>
        Task UpdateAsync(TaskEntity task);

        /// <summary>
        /// Guardar todos los cambios pendientes (ADD, UPDATE, DELETE) a la base de datos
        /// </summary>
        Task<int> SaveChangesAsync();
    }
}
