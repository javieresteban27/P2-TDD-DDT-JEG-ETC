using API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nucleo.Modelos;

namespace APITest.Controllers;

[TestClass]
public sealed class ProyectosControllerGetRolTests
{
    private Datos datos = null!;
    private ProyectosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        datos = new Datos();

        // Id explícito: con Id <= 0 GuardarRol asigna -1 (fallo latente, Bloque 3).
        datos.GuardarRol(new Rol { Id = 2, Nombre = "Gestor", Descripcion = "Gestiona el proyecto" });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        controller = new ProyectosController(datos);
    }

    [TestMethod]
    public void GetRol_UsuarioAsignado_DevuelveOkConElRol()
    {
        // Act
        IActionResult respuesta = controller.GetRol(1, 1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;
        RolResumen rol = (RolResumen)resultadoOk.Value!;

        Assert.IsNotNull(rol);
        Assert.AreEqual(2, rol.IdRol);
        Assert.AreEqual("Gestor", rol.Nombre);
        Assert.AreEqual("Gestiona el proyecto", rol.Descripcion);
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(-1, 1)]
    [DataRow(1, 0)]
    [DataRow(1, -1)]
    public void GetRol_IdNoValido_DevuelveBadRequest(int idProyecto, int idUsuario)
    {
        // Act
        IActionResult respuesta = controller.GetRol(idProyecto, idUsuario);

        // Assert 400
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    [TestMethod]
    [DataRow(999, 1)]   // el proyecto no existe
    [DataRow(1, 999)]   // el usuario no existe
    [DataRow(1, 2)]     // el usuario existe pero no está asignado al proyecto
    public void GetRol_ProyectoOUsuarioSinRol_DevuelveNotFound(int idProyecto, int idUsuario)
    {
        // Act
        IActionResult respuesta = controller.GetRol(idProyecto, idUsuario);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void GetRol_AsignacionConRolInexistente_DevuelveNotFound()
    {
        // Arrange: el usuario 2 está asignado a un rol que no existe
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 2, IdRol = 99 });

        // Act
        IActionResult respuesta = controller.GetRol(1, 2);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }
}