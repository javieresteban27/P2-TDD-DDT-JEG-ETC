using BackEnd;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly Datos _datos;

        public UsuariosController()
        {
            _datos = new Datos();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var usuarios = _datos.LeerUsuarios();

            return Ok(usuarios);

        }

        [HttpGet("{idUsuario}")]
        public IActionResult Get(int idUsuario)
        {
            var usuario = _datos.LeerUsuario(idUsuario);

            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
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
    }
}
