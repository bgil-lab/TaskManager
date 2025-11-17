using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Domain.Entities
{
    /// <summary>
    /// Entidad de User
    /// </summary>
    public class UserEntity
    {
        #region Declaraciones

        /// <summary>
        /// Identificador de user 
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Nombre de usuario 
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Contraseña 
        /// </summary>
        public string Password { get; private set; }

     
        #endregion
        #region Construtor

        /// <summary>
        /// Constructor de entidad usuario 
        /// </summary>
        /// <param name="name">Nombre de la Tarea</param>
        public UserEntity(string name)
        {
            Name = name;
        }
        #endregion

    }
}
