using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.Models;
using TaskManager.Domain.Entity;
using TaskManager.Domain.Interface;

namespace TaskManager.Application.Services
{
    /// <summary>
    /// Interface de TaskService
    /// </summary>
    public interface IUserService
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
    public class UserService
    {
        #region Definicion
        /// <summary>
        /// Interfaz asociada a la clase 
        /// </summary>
        private readonly IUserRepository _repo;
        #endregion

        /// <summary>
        /// Constructor de clase TaskService 
        /// </summary>
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

    }
}
