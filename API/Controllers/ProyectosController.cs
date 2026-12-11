using BackEnd;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProyectosController : ControllerBase
    {
        private readonly Datos _datos;

        public ProyectosController()
        {
            _datos = new Datos();
        }

        [HttpGet]
        public IActionResult Get()
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }

    public record ProyectoResumen(int IdProyecto, string Nombre, string? Siglas);
}