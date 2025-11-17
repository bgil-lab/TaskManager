using Mapster;
using TaskManager.Application.Models;
using TaskManager.Domain.Entity;

namespace TaskManager.Application.Mapping
{
    /// <summary>
    /// Clase para configuracion de mapeo de entidades a Dto
    /// </summary>
    public class MappingConfig : IRegister
    {
        /// <summary>
        /// Metodo de registro de modelos de mapeo
        /// </summary>  
        /// <param name="config">modelo de conversion</param>
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<TaskDto, TaskEntity>();
            config.NewConfig<TaskEntity, TaskDto>();
              /*.MapWith(src => new TaskDto(src.Id, src.Title, src.IsCompleted)); */// <-- ¡Importante!
        }
    }
}
