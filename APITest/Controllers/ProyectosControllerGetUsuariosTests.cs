using API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nucleo.Modelos;

namespace APITest.Controllers;

[TestClass]
public sealed class ProyectosControllerGetUsuariosTests
{
    private Datos datos = null!;
    private ProyectosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        datos = new Datos();
        controller = new ProyectosController(datos);
    }

    [TestMethod]
    public void GetUsuarios_ProyectoConUsuarios_DevuelveOkConLosUsuarios()
    {
        // Arrange
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 1 });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 2, IdRol = 2 });

        // Act
        IActionResult respuesta = controller.GetUsuarios(1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;
        List<UsuarioProyectoResumen> usuarios =
            ((IEnumerable<UsuarioProyectoResumen>)resultadoOk.Value!).ToList();

        Assert.AreEqual(2, usuarios.Count);

        UsuarioProyectoResumen administrador = usuarios.Single(u => u.IdUsuario == 1);
        Assert.AreEqual("Administrador", administrador.Nombre);
        Assert.AreEqual("Sistema General", administrador.Apellidos);
        Assert.AreEqual("uadmin@ubu.es", administrador.Mail);

        Assert.IsTrue(usuarios.Any(u => u.IdUsuario == 2));
    }

    [TestMethod]
    public void GetUsuarios_ProyectoSinUsuarios_DevuelveOkConListaVacia()
    {
        // Act
        IActionResult respuesta = controller.GetUsuarios(1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;
        IEnumerable<UsuarioProyectoResumen> usuarios =
            (IEnumerable<UsuarioProyectoResumen>)resultadoOk.Value!;

        Assert.AreEqual(0, usuarios.Count());
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-100)]
    public void GetUsuarios_IdNoValido_DevuelveBadRequest(int idProyecto)
    {
        // Act
        IActionResult respuesta = controller.GetUsuarios(idProyecto);

        // Assert 400
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    [TestMethod]
    public void GetUsuarios_ProyectoInexistente_DevuelveNotFound()
    {
        // Act
        IActionResult respuesta = controller.GetUsuarios(999);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }
}