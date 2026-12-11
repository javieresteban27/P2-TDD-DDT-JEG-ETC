using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace APITest.Controllers;

[TestClass]
public sealed class ProyectosControllerGetTests
{
    private ProyectosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        controller = new ProyectosController();
    }

    [TestMethod]
    public void Get_DatosIniciales_DevuelveOkConElProyectoDePrueba()
    {
        IActionResult respuesta = controller.Get();

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;
        List<ProyectoResumen> proyectos =
            ((IEnumerable<ProyectoResumen>)resultadoOk.Value!).ToList();

        Assert.AreEqual(1, proyectos.Count);
        Assert.AreEqual(1, proyectos[0].IdProyecto);
        Assert.AreEqual("Proyecto test", proyectos[0].Nombre);
        Assert.AreEqual("PT", proyectos[0].Siglas);
    }
}