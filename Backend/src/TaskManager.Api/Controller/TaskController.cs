using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Models;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controller
{
    /// <summary>
    /// Controllers for taks
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        #region Definicion

        /// <summary>
        /// Interface de servicio de task
        /// </summary>
        private readonly ITaskService _service;

        #endregion

        #region Metodos iniciales
        /// <summary>
        /// Construtor de clase
        /// </summary>
        /// <param name="service">The internal Id (GUID) of the Player</param>
        public TasksController(ITaskService service)
        {
            _service = service;
        }
        #endregion

        /// <summary>
        /// consultar Tareas
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="404">Not Found</response>
        [Route("GetAll")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var task = await _service.GetAll();
            return Ok(task);
        }

        /// <summary>
        /// consultar Tareas
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="404">Not Found</response>
        [Route("Get")]
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _service.GetById(id);
            return Ok(task);
        }

        /// <summary>
        /// Creacion de Tarea
        /// </summary>
        /// <param name="request">Tarea a crear</param>
        /// <response code="200">OK</response>
        /// <response code="404">Not Found</response>

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTask request)
        {
            if (!ModelState.IsValid)
            {
                // Retorna los errores de FluentValidation (que están en el ModelState)
                return BadRequest(ModelState);
            }

            _service.AddTask(request);
            return Ok();
        }


        /// <summary>
        /// actulizacion de Tarea
        /// </summary>
        /// <param name="request">Tarea a crear</param>
        /// <response code="200">OK</response>
        /// <response code="404">Not Found</response>

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UptadeTask request)
        {
            if (!ModelState.IsValid)
            {
                // Retorna los errores de FluentValidation (que están en el ModelState)
                return BadRequest(ModelState);
            }

            _service.UpdateTask(request);
            return Ok();
        }
        /// <summary>
        /// Eliminar de Tarea
        /// </summary>
        /// <param name="request">Tarea a crear</param>
        /// <response code="200">OK</response>
        /// <response code="404">Not Found</response>

        [HttpDelete]
        public async Task<IActionResult> Delete(CreateTask id)
        {

            _service.DeleteTask(id);
            return Ok();
        }

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetTask(int id)
        //{
        //    var task = await _service.GetTaskAsync(id);
        //    return Ok(task);
        //}
        //readonly List<string> fruits = new List<string> { "Apple", "Banana", "Cherry" };



        //[HttpGet(Name = "RetrieveById")]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult<List<string>> nGetByIdAsync()
        //{
        //    return fruits;
        //}

    }
}