using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerFiltrosTests
{
    [TestMethod]
    [DataRow(null, null, 2)]
    [DataRow("Tester", null, 1)]
    [DataRow("tester", null, 1)]
    [DataRow("Xyz", null, 0)]
    [DataRow(null, true, 2)]
    [DataRow(null, false, 0)]
    [DataRow("Administrador", true, 1)]
    [DataRow("Administrador", false, 0)]
    public void Get_ConFiltros_DevuelveOkConLosUsuariosEsperados(
        string? nombre, bool? activo, int esperados)
    {
        var controller = new UsuariosController();

        IActionResult respuesta = controller.Get(nombre, activo);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var ok = (OkObjectResult)respuesta;
        var usuarios = (IEnumerable<Usuario>)ok.Value!;
        Assert.AreEqual(esperados, usuarios.Count());
    }
}