using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Interface;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Infrastructure
{
    /// <summary>
    /// Clase para la injeccion de dependecias de Infrastructure
    /// </summary>
    public static class InfrastructureExtensions
    {
        /// <summary>
        ///  Construtor configuracion de connexion desde api
        /// </summary>
        /// <param name="connectionString">Cadena de conexion a la base</param>

        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, string connectionString)
        {

            // Registrar EF Core con PostgreSQL
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            // Registrar repositorios concretos
            services.AddScoped<ITaskRepository, TaskRepository>();

            return services;
        }
    }
}
