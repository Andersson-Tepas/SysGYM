using Microsoft.AspNetCore.Mvc;
using SysGym.Application.Services;
using SysGym.Domain.Entities;

namespace SysGym.WebAPI.Controllers
{
    [Route("api/rol")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly RolServices _services;

        public RolController(RolServices services)
        {
            _services = services;
        }

        // GET: api/rol
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> Get()
        {
            var roles = await _services.ObtenerRolesActivosAsync();
            return Ok(roles);
        }

        // GET: api/rol/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rol>> Get(int id)
        {
            try
            {
                var rol = await _services.ObtenerRolPorIdAsync(id);

                if (rol == null)
                    return NotFound($"No se encontró un rol activo con ID {id}");

                return Ok(rol);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error interno en el servidor: {ex.Message}");
            }
        }

        // POST: api/rol
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Rol rol)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _services.AgregarRolAsync(rol);

            if (resultado.StartsWith("Error"))
                return BadRequest(resultado);

            return Ok(resultado);
        }

        // PUT: api/rol/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Rol rol)
        {
            try
            {
                rol.IdRol = id;
                var resultado = await _services.ModificarRolAsync(rol);

                if (resultado.StartsWith("Error"))
                    return BadRequest(resultado);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error interno en el servidor: {ex.Message}");
            }
        }

        // DELETE: api/rol/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Opcional: si quieres desactivar en lugar de eliminar, puedes usar ModificarRolAsync con Estado = false
            return Ok($"Funcionalidad de eliminar rol con ID {id} pendiente de implementación");
        }
    }
}