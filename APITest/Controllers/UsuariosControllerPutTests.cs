using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerPutTests
{
    [TestMethod]
    public void Put_UsuarioExistente_ModificaLosDatosYConservaLaPassword()
    {
        var controller = new UsuariosController();
        var original = (Usuario)((OkObjectResult)controller.Get(1)).Value!;
        string hashOriginal = original.Password.Hash;

        IActionResult respuesta = controller.Put(1, CrearCambios());

        Assert.IsInstanceOfType<NoContentResult>(respuesta);

        var modificado = (Usuario)((OkObjectResult)controller.Get(1)).Value!;
        Assert.AreEqual("Nuevo", modificado.Nombre);
        Assert.AreEqual("Apellido Nuevo", modificado.Apellidos);
        Assert.AreEqual("nuevo@ubu.es", modificado.Mail);
        Assert.AreEqual(hashOriginal, modificado.Password.Hash);
    }

    [TestMethod]
    public void Put_UsuarioInexistente_DevuelveNotFound()
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Put(999, CrearCambios());

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Put_IdNoValido_DevuelveBadRequest(int idUsuario)
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Put(idUsuario, CrearCambios());

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    [TestMethod]
    public void Put_CuerpoNull_DevuelveBadRequest()
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Put(1, null!);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    [TestMethod]
    public void Put_CorreoDeOtroUsuario_DevuelveConflict()
    {
        var controller = new UsuariosController();
        var cambios = CrearCambios();
        cambios.Mail = "utester@ubu.es";

        IActionResult respuesta = controller.Put(1, cambios);

        Assert.IsInstanceOfType<ConflictResult>(respuesta);
    }

    private static Usuario CrearCambios()
    {
        return new Usuario
        {
            Nombre_usuario = "unuevo",
            Nombre = "Nuevo",
            Apellidos = "Apellido Nuevo",
            Mail = "nuevo@ubu.es"
        };
    }
}