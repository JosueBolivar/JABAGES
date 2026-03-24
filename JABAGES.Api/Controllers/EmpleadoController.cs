using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JABAGES.Application.Interfaces;
using JABAGES.Application.DTOs;
using JABAGES.Application.Services;

namespace JABAGES.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoService _service;
        public EmpleadoController(IEmpleadoService service)
        {
            _service = service;
        }

        // GET: api/empleado/obtenertodos
        [HttpGet]
        [Route("ObtenerTodos")]
        public async Task<ActionResult<EmpleadoDto>> ObtenerTodos()
        {
            var empleados = await _service.ObtenerTodosAsync();
            return Ok(empleados);
        }

        // GET: api/empleado/5
        //[HttpGet("{id}")]
        [HttpGet]
        [Route("ObtenerPorId/{id}")]
        public async Task<ActionResult> ObtenerPorId(int id)
        {
            var empleado = await _service.ObtenerPorIdAsync(id);

            if (empleado == null)
                return NotFound(new { mensaje = "Empleado no encontrado" });

            return Ok(empleado);
        }

        // POST: api/empleado
        [HttpPost]
        [Route("Crear")]
        public async Task<ActionResult> Crear(CrearEmpleadoDto dto)
        {
            var id = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId),
                new { id }, dto);
        }

        // PUT: api/empleado/5
        [HttpPut]
        [Route("EditarSalario/{id}")]
        public async Task<ActionResult> ActualizarSalario(int id, decimal salario)
        { 
            var actualizado = await _service.ActualizarSalarioAsync(id, salario);
            if (!actualizado)
                return NotFound(new { mensaje = "Empleado no encontrado" });
            
            return NoContent();
        }

        // POST: api/empleado/5
        [HttpPost]
        [Route("Editar/{id}")]
        public async Task<ActionResult> Editar(EditarEmpleadoDto dto)
        {
            var actualizado = await _service.ActualizarAsync(dto);
            if (!actualizado)
                return NotFound(new { mensaje = "Empleado no encontrado" });

            return NoContent();
        }

        // DELETE: api/empleado/5
        [HttpDelete]
        [Route("Eliminar/{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Empleado no encontrado" });
            
            return NoContent();
        }
    }
}
