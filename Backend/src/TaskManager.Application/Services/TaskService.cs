using  Mapster;
using  TaskManager.Application.Models;
using  TaskManager.Domain.Entity;
using  TaskManager.Domain.Interface;
namespace TaskManager.Application.Services;

/// <summary>
/// Interface de TaskService
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Metodo de consulta de task
    /// </summary>
    Task<List<TaskDto>> GetAll();

    /// <summary>
    /// Metodo para crear task
    /// </summary>
    void AddTask(CreateTask dto);
    
    /// <summary>
    /// Metodo para crear task
    /// </summary>
    void UpdateTask(UptadeTask dto);
    
    /// <summary>
    /// Metodo para crear task
    /// </summary>
    void DeleteTask(CreateTask dto);

    /// <summary>
    /// Metodo para crear task
    /// </summary>
    Task<TaskDto> GetById(int dto);

}

/// <summary>
/// Logica asociada con Task 
/// </summary>
public class TaskService : ITaskService
{
    #region Definicion
    /// <summary>
    /// Interfaz asociada a la clase 
    /// </summary>
    private readonly ITaskRepository _repo;
    #endregion
    
    /// <summary>
    /// Constructor de clase TaskService 
    /// </summary>
    public TaskService(ITaskRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Metodo de consulta de task
    /// </summary>
    public async Task<List<TaskDto>> GetAll()
    {
        List<TaskEntity>? entity = await _repo.GetAllAsync();
        var Dto = entity.Adapt<List<TaskDto>>();
        return Dto;
    }
    /// <summary>
    /// Metodo de consulta de task por Id
    /// </summary>
    public async Task<TaskDto> GetById(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        var Dto = entity.Adapt<TaskDto>();
        return Dto;
    }

    /// <summary>
    /// Metodo para agregar taks
    /// </summary>
    public async void AddTask(CreateTask Value)
    {
        var entity = Value.Adapt<TaskEntity>();
        _repo.Add(entity);
    }

    /// <summary>
    /// Metodo de aculizar de task
    /// </summary>
    public async void UpdateTask(UptadeTask Value)
    {
        var entity = Value.Adapt<TaskEntity>();
        _repo.Update(entity);
    }

    /// <summary>
    /// Metodo de aculizar de task
    /// </summary>
    public async void DeleteTask(CreateTask Value)
    {
        var entity = Value.Adapt<TaskEntity>();
        _repo.Delete(entity);
    }

}