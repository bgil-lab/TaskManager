using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Entity;

namespace TaskManager.Infrastructure.Configurations
{
    /// <summary>
    /// Esta clase define cómo la Entidad TaskEntity se mapea a la base de datos
    /// </summary>
    public class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        /// <summary>
        /// Metodo de configuracion para mapeo de task 
        /// </summary>
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            // Mapea la Entidad a una Tabla llamada 'Tasks' (Por defecto, es el nombre del DbSet)
            builder.ToTable("Tasks");

            // Configura la clave primaria (Id)
            builder.HasKey(t => t.Id);

            // Asigna un valor por defecto al crear un nuevo registro (PostgreSQL)
            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            // Configura la propiedad Title
            builder.Property(t => t.Title)
                .HasMaxLength(250) // Restricción de longitud en la DB
                .IsRequired();  

            // Configura la propiedad Tag
            builder.Property(t => t.Tag)
                .HasMaxLength(250);

            // Configura IsCompleted
            builder.Property(t => t.IsCompleted)
                .IsRequired()
                .HasField("_isCompleted");

            // Opcional: Configura el constructor que EF Core debe usar al leer datos.
            // Esto permite que el constructor con parámetros que define tu dominio sea usado para la creación, 
            // mientras que EF Core usa este mapeo para la lectura/hidratación.
            // Para tu caso simple, el constructor privado es a menudo suficiente, pero esto es más explícito.
            /*
            builder.HasKey(t => t.Id);
            builder.HasOne<TaskEntity>().WithOne().HasForeignKey();
            
            builder.HasOne<TaskEntity>().WithOne().HasForeignKey();
            */
        }
    }
}
