using Microsoft.AspNetCore.Mvc;
using SysGym.Application.Services;
using SysGym.Domain.Entities;

namespace SysGym.WebAPI.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioServices _services;

        public UsuarioController(UsuarioServices services)
        {
            _services = services;
        }

        // GET: api/usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> Get()
        {
            var usuarios = await _services.ObtenerUsuariosActivosAsync();
            return Ok(usuarios);
        }

        // GET: api/usuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> Get(int id)
        {
            try
            {
                var usuario = await _services.ObtenerUsuarioPorIdAsync(id);

                if (usuario == null)
                    return NotFound($"No se encontró un usuario activo con ID {id}");

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error interno en el servidor: {ex.Message}");
            }
        }

        // POST: api/usuario
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _services.AgregarUsuarioAsync(usuario);

            if (resultado.StartsWith("Error"))
                return BadRequest(resultado);

            return Ok(resultado);
        }

        // PUT: api/usuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Usuario usuario)
        {
            try
            {
                usuario.IdUsuario = id;
                var resultado = await _services.ModificarUsuarioAsync(usuario);

                if (resultado.StartsWith("Error"))
                    return BadRequest(resultado);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrió un error interno en el servidor: {ex.Message}");
            }
        }

        // DELETE: api/usuario/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Opcional: desactivar usuario en lugar de eliminar físicamente
            return Ok($"Funcionalidad de eliminar usuario con ID {id} pendiente de implementación");
        }
    }
}
