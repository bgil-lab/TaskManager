
using FluentValidation;
namespace TaskManager.Application.Models;

/// <summary>
/// Clase Data Transfer Object de task
/// </summary>
public record TaskDto(Guid Id, string Title, string Tag , bool IsCompleted);

/// <summary>
/// Modelo de creacion de tareas
/// </summary>
public class CreateTask : AbstractValidator<TaskDto>
{
    /// <summary>
    /// Validaciones del modelo
    /// </summary>
    public CreateTask()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);
    }
}

/// <summary>
/// Modelo de actulizacion de tareas
/// </summary
public class UptadeTask : AbstractValidator<TaskDto>
{
    /// <summary>
    /// Validaciones del modelo
    /// </summary>
    public UptadeTask()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);
        RuleFor(x => x.Id)
            .NotNull();
    }
}
