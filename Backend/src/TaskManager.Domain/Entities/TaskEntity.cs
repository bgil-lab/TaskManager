
namespace TaskManager.Domain.Entity;

/// <summary>
/// Entidad de Task
/// </summary>
public class TaskEntity
{
    #region Declaraciones

    /// <summary>
    /// Identificador de tarea 
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Titulo 
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Indicador de Tarea Completa 
    /// </summary>
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// Indicador de Tarea Completa 
    /// </summary>
    public string Tag { get; private set; }

    /// <summary>
    /// Indicador de Tarea Completa 
    /// </summary>
    private bool _isCompleted; // Campo de respaldo
    #endregion
    #region Construtor

    /// <summary>
    /// Constructor de entidad task 
    /// </summary>
    /// <param name="title">Nombre de la Tarea</param>
    public TaskEntity(string title)
    {
        Title = title;
        IsCompleted = false;
    }
    #endregion
    #region Metodos Generales
    
    /// <summary>
    /// Metodo de completado 
    /// </summary>
    public void Complete()
    {
        // Regla de negocio
        if (_isCompleted)
            throw new InvalidOperationException("Task already completed.");
        _isCompleted = true; // Solo el método interno puede modificar
    }
    #endregion
}