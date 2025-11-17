
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Entity;
using TaskManager.Infrastructure.Configurations;

namespace TaskManager.Infrastructure;

/// <summary>
/// Clase de configuracion del contexto de la aplicacion 
/// </summary>
public class AppDbContext : DbContext
{
    #region Entidades 

    /// <summary>
    /// Entidad de Taks
    /// </summary>
    public DbSet<TaskEntity> Tasks { get; set; }
    
    /// <summary>
    /// Entidad de Users
    /// </summary>
    public DbSet<UserEntity> Users { get; set; }

    #endregion
    #region constructor  

    /// <summary>
    /// Configuracion del contexto de la base de datos para la aplicacion.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    /// <summary>
    /// Constructor de modelos de la aplicacion
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica la configuración de mapeo para la entidad Task
        modelBuilder.ApplyConfiguration(new TaskConfiguration());
    }
    #endregion
}
