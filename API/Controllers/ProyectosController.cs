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

        [ActivatorUtilitiesConstructor]
        public ProyectosController() : this(new Datos())
        {
        }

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

        private bool TryObtenerAsignacion(
    int idProyecto,
    int idUsuario,
    [NotNullWhen(true)] out AsignacionProyecto? asignacion,
    [NotNullWhen(false)] out IActionResult? error)
        {
            asignacion = null;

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

            asignacion = _datos.LeerAsignacion(idProyecto, idUsuario);

            if (asignacion == null)
            {
                error = NotFound();
                return false;
            }

            error = null;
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
}