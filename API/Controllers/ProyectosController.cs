using BackEnd;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProyectosController : ControllerBase
    {
        private readonly Datos _datos;

        public ProyectosController() : this(new Datos())
        {
        }

        [ActivatorUtilitiesConstructor]

        public ProyectosController(Datos datos)
        {
            _datos = datos;
        }

        [HttpGet]
        public IActionResult Get()
        {
            IEnumerable<ProyectoResumen> proyectos = _datos.LeerProyectos()
                .Select(p => new ProyectoResumen(p.IdProyecto, p.Nombre, p.Siglas))
                .ToList();

            return Ok(proyectos);
        }

        [HttpGet("{idProyecto}")]
        public IActionResult Get(int idProyecto)
        {
            if (!TryObtenerProyecto(idProyecto, out Proyecto? proyecto, out IActionResult? error))
            {
                return error;
            }

            return Ok(new ProyectoDetalle(
                proyecto.IdProyecto,
                proyecto.Nombre,
                proyecto.Descripcion,
                proyecto.Siglas,
                proyecto.Activo,
                proyecto.Estado.ToString()));
        }

        [HttpGet("{idProyecto}/usuarios")]
        public IActionResult GetUsuarios(int idProyecto)
        {
            if (!TryObtenerProyecto(idProyecto, out _, out IActionResult? error))
            {
                return error;
            }

            IEnumerable<UsuarioProyectoResumen> usuarios = _datos.LeerUsuariosDeProyecto(idProyecto)
                .Select(u => new UsuarioProyectoResumen(
                    u.IdUsuario,
                    u.Nombre,
                    u.Apellidos,
                    u.Mail))
                .ToList();

            return Ok(usuarios);
        }

        [HttpGet("{idProyecto}/usuarios/{idUsuario}/rol")]
        public IActionResult GetRol(int idProyecto, int idUsuario)
        {
            if (!TryObtenerAsignacion(idProyecto, idUsuario, out AsignacionProyecto? asignacion, out IActionResult? error))
            {
                return error;
            }

            Rol? rol = _datos.LeerRol(asignacion.IdRol);

            if (rol == null)
            {
                return NotFound();
            }

            return Ok(new RolResumen(rol.Id, rol.Nombre, rol.Descripcion));
        }

        [HttpPost("{idProyecto}/usuarios")]
        public IActionResult AsignarUsuario(int idProyecto, AsignarUsuarioRequest? peticion)
        {
            if (peticion is null || peticion.IdUsuario <= 0 || peticion.IdRol <= 0)
            {
                return BadRequest();
            }

            if (!TryObtenerProyectoYUsuario(idProyecto, peticion.IdUsuario, out IActionResult? error))
            {
                return error;
            }

            if (_datos.LeerRol(peticion.IdRol) == null)
            {
                return NotFound();
            }

            try
            {
                _datos.GuardarAsignacion(new AsignacionProyecto
                {
                    IdProyecto = idProyecto,
                    IdUsuario = peticion.IdUsuario,
                    IdRol = peticion.IdRol
                });
            }
            catch (ArgumentException)
            {
                return Conflict();
            }

            return CreatedAtAction(
                nameof(GetRol),
                new { idProyecto, idUsuario = peticion.IdUsuario },
                new AsignacionResumen(idProyecto, peticion.IdUsuario, peticion.IdRol));
        }

        [HttpPut("{idProyecto}/usuarios/{idUsuario}/rol")]
        public IActionResult ModificarRol(int idProyecto, int idUsuario, ModificarRolRequest? peticion)
        {
            if (peticion is null || peticion.IdRol <= 0)
            {
                return BadRequest();
            }

            if (!TryObtenerAsignacion(idProyecto, idUsuario, out _, out IActionResult? error))
            {
                return error;
            }

            if (_datos.LeerRol(peticion.IdRol) == null)
            {
                return NotFound();
            }

            _datos.ModificarAsignacion(idProyecto, idUsuario, peticion.IdRol);

            return NoContent();
        }

        [HttpDelete("{idProyecto}/usuarios/{idUsuario}")]
        public IActionResult QuitarUsuario(int idProyecto, int idUsuario)
        {
            if (!TryObtenerAsignacion(idProyecto, idUsuario, out _, out IActionResult? error))
            {
                return error;
            }

            _datos.EliminarAsignacion(idProyecto, idUsuario);

            return NoContent();
        }

        [HttpGet("{idProyecto}/usuarios/{idUsuario}/acceso")]
        public IActionResult GetAcceso(int idProyecto, int idUsuario)
        {
            if (!TryObtenerProyectoYUsuario(idProyecto, idUsuario, out IActionResult? error))
            {
                return error;
            }

            return Ok(new AccesoResumen(_datos.TieneAcceso(idProyecto, idUsuario)));
        }

        private bool TryObtenerProyecto(
            int idProyecto,
            [NotNullWhen(true)] out Proyecto? proyecto,
            [NotNullWhen(false)] out IActionResult? error)
        {
            proyecto = null;
            error = null;

            if (idProyecto <= 0)
            {
                error = BadRequest();
                return false;
            }

            proyecto = _datos.LeerProyecto(idProyecto);

            if (proyecto == null)
            {
                error = NotFound();
                return false;
            }

            return true;
        }

        private bool TryObtenerProyectoYUsuario(
            int idProyecto,
            int idUsuario,
            [NotNullWhen(false)] out IActionResult? error)
        {
            if (idUsuario <= 0)
            {
                error = BadRequest();
                return false;
            }

            if (!TryObtenerProyecto(idProyecto, out _, out error))
            {
                return false;
            }

            if (_datos.LeerUsuario(idUsuario) == null)
            {
                error = NotFound();
                return false;
            }

            return true;
        }

        private bool TryObtenerAsignacion(
            int idProyecto,
            int idUsuario,
            [NotNullWhen(true)] out AsignacionProyecto? asignacion,
            [NotNullWhen(false)] out IActionResult? error)
        {
            asignacion = null;

            if (!TryObtenerProyectoYUsuario(idProyecto, idUsuario, out error))
            {
                return false;
            }

            asignacion = _datos.LeerAsignacion(idProyecto, idUsuario);

            if (asignacion == null)
            {
                error = NotFound();
                return false;
            }

            return true;
        }
    }

    public record ProyectoResumen(int IdProyecto, string Nombre, string? Siglas);
    public record ProyectoDetalle(
    int IdProyecto,
    string Nombre,
    string? Descripcion,
    string? Siglas,
    bool Activo,
    string Estado);

    public record UsuarioProyectoResumen(
    int IdUsuario,
    string Nombre,
    string Apellidos,
    string Mail);

    public record RolResumen(
    int IdRol,
    string Nombre,
    string? Descripcion);

    public record AsignarUsuarioRequest(int IdUsuario, int IdRol);
    public record ModificarRolRequest(int IdRol);
    public record AsignacionResumen(int IdProyecto, int IdUsuario, int IdRol);
    public record AccesoResumen(bool TieneAcceso);
}