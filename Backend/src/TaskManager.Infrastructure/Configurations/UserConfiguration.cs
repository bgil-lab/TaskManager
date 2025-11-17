using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Entity;

namespace TaskManager.Infrastructure.Configurations
{
    public class UserConfiguration: IEntityTypeConfiguration<UserEntity>
    {

        /// <summary>
        /// Metodo de configuracion para mapeo de task 
        /// </summary>
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            // Mapea la Entidad a una Tabla llamada 'Tasks' (Por defecto, es el nombre del DbSet)
            builder.ToTable("Users");

            // Configura la clave primaria (Id)
            builder.HasKey(t => t.Id);

            // Asigna un valor por defecto al crear un nuevo registro (PostgreSQL)
            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            // Configura la propiedad Title
            builder.Property(t => t.Name)
                .HasMaxLength(250) // Restricción de longitud en la DB
                .IsRequired();      // No puede ser nulo

            // Configura IsCompleted
            builder.Property(t => t.Password)
                .IsRequired();

        }
    }
}
