using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.Mapping;
using TaskManager.Application.Models;
using TaskManager.Application.Services;

namespace TaskManager.Application
{
    /// <summary>
    /// Clase para la injeccion de dependecias de Application
    /// </summary>
    public static class ApplicationExtensions
    {
        /// <summary>
        ///  Construtor 
        /// </summary>
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IMapper, ServiceMapper>();

            // Registrar repositorios servicios
            services.AddScoped<ITaskService, TaskService>();

            // Mapster configuration
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(typeof(MappingConfig).Assembly);
            services.AddSingleton(config);
            services.AddFluentValidationAutoValidation();

            // configuration models
            services.AddValidatorsFromAssemblyContaining<CreateTask>();
            services.AddValidatorsFromAssemblyContaining<UptadeTask>();
            return services;
        }
    }
}
