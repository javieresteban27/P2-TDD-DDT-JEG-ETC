using API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerDeleteTests
{
    [TestMethod]
    public void Delete_UsuarioExistente_DevuelveNoContentYElUsuarioDejaDeExistir()
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Delete(2);

        Assert.IsInstanceOfType<NoContentResult>(respuesta);
        Assert.IsInstanceOfType<NotFoundResult>(controller.Get(2));
    }

    [TestMethod]
    public void Delete_UsuarioInexistente_DevuelveNotFound()
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Delete(999);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Delete_IdNoValido_DevuelveBadRequest(int idUsuario)
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Delete(idUsuario);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }
}