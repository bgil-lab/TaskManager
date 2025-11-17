using Microsoft.EntityFrameworkCore;
using  TaskManager.Domain.Entity;
using  TaskManager.Domain.Interface;

namespace TaskManager.Infrastructure.Repositories;

/// <summary>
///  Clase para el manejo de accion de Task
/// </summary>
public class TaskRepository : ITaskRepository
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
    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }
    #endregion
    #region Metodos Generales

    /// <summary>
    /// Metodo traer pasa por id 
    /// </summary>
    /// <param name="id">Identificacion de tarea</param>
    public async Task<TaskEntity?> GetByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    /// <summary>
    /// Metodo para consultar todas las tareas 
    /// </summary>
    public async Task<List<TaskEntity>> GetAllAsync()
    {
        // Usa el DbSet<TaskEntity> para consultar la base de datos
        return await _context.Tasks.ToListAsync();
    }

    /// <summary>
    /// Metodo crear tareas 
    /// </summary>
    /// <param name="task">Tarea nueva</param>
    public void Add(TaskEntity task)
    {
        // Marca la entidad como 'Added' en el contexto de EF Core
        _context.Tasks.Add(task);

        // NOTA: Los cambios NO se guardan inmediatamente aquí.
        // Esperan a que se llame a SaveChangesAsync().
    }

    /// <summary>
    /// Metodo crear tareas y guarda directo
    /// </summary>
    /// <param name="task">Tarea nueva</param>
    public async Task AddAsync(TaskEntity task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Metodo crear tareas 
    /// </summary>
    /// <param name="task">Tarea nueva</param>
    public void Update(TaskEntity task)
    {
        _context.Tasks.Update(task);
    }

    /// <summary>
    /// Metodo elinar tarea 
    /// </summary>
    /// <param name="task">Tarea nueva</param>
    public void Delete(TaskEntity task)
    {
        _context.Tasks.Remove(task);
    }

    /// <summary>
    /// Metodo actulizacion tareas y guarda directo
    /// </summary>
    /// <param name="task">Tarea nueva</param>
    public async Task UpdateAsync(TaskEntity task)
    {
        _context.Tasks.Update(task);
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