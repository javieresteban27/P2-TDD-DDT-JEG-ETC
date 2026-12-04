using API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerGetPorIdTests
{
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-100)]
    public void Get_IdNoValido_DevuelveBadRequest(int idUsuario)
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Get(idUsuario);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }
}