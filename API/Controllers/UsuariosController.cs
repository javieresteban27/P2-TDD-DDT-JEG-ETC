using BackEnd;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Nucleo.Modelos;
using Nucleo.Seguridad;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly Datos _datos;

        public UsuariosController() : this(new Datos())
        {
        }

        [ActivatorUtilitiesConstructor]
        public UsuariosController(Datos datos)
        {
            _datos = datos;
        }

        [HttpGet]
        public IActionResult Get(string? nombre = null, bool? activo = null)
        {
            var usuarios = _datos.LeerUsuarios(nombre, activo);

            return Ok(usuarios);

        }

        [HttpGet("{idUsuario}")]
        public IActionResult Get(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                return BadRequest();
            }

            Usuario? usuario = _datos.LeerUsuario(idUsuario);

            return usuario is null ? NotFound() : Ok(usuario);
        }

        [HttpPost]
        public IActionResult Post(Usuario nuevoUsuario)
        {
            try
            {
                Usuario resultado = _datos.GuardarUsuario(nuevoUsuario);
                
                return CreatedAtAction( nameof(Get), new { idUsuario = nuevoUsuario.IdUsuario }, nuevoUsuario );
            }
            catch (ArgumentNullException)
            {
                return BadRequest();
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        [HttpPut("{idUsuario}")]
        public IActionResult Put(int idUsuario, Usuario usuario)
        {
            if (idUsuario <= 0 || usuario is null)
            {
                return BadRequest();
            }

            try
            {
                Usuario? modificado = _datos.ModificarUsuario(idUsuario, usuario);

                return modificado is null ? NotFound() : NoContent();
            }
            catch (ArgumentException)
            {
                return Conflict();
            }
        }

        [HttpDelete("{idUsuario}")]
        public IActionResult Delete(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                return BadRequest();
            }

            Usuario? eliminado = _datos.EliminarUsuario(idUsuario);

            return eliminado is null ? NotFound() : NoContent();
        }

        [HttpPost("validar")]
        public IActionResult Validar(ValidarCredencialesRequest? peticion)
        {
            if (peticion == null ||
                string.IsNullOrWhiteSpace(peticion.Login) ||
                string.IsNullOrWhiteSpace(peticion.Password))
            {
                return BadRequest();
            }

            Usuario? usuario = _datos.LeerUsuarioPorLogin(peticion.Login);

            if (usuario == null || !usuario.CompruebaPassword(peticion.Password))
            {
                return Unauthorized();
            }

            return Ok();
        }

        [HttpPatch("{idUsuario}/password")]
        public IActionResult CambiarPassword(int idUsuario, CambiarPasswordRequest? peticion)
        {
            if (idUsuario <= 0 ||
                peticion == null ||
                string.IsNullOrWhiteSpace(peticion.PasswordActual) ||
                string.IsNullOrWhiteSpace(peticion.PasswordNueva) ||
                !ServicioContrasenas.EsValida(peticion.PasswordNueva))
            {
                return BadRequest();
            }

            Usuario? usuario = _datos.LeerUsuario(idUsuario);

            if (usuario == null)
            {
                return NotFound();
            }

            if (!usuario.CambiaPassword(peticion.PasswordActual, peticion.PasswordNueva))
            {
                return Conflict();
            }

            return NoContent();
        }
    }

    public record ValidarCredencialesRequest(string? Login, string? Password);

    public record CambiarPasswordRequest(string? PasswordActual, string? PasswordNueva);
}
