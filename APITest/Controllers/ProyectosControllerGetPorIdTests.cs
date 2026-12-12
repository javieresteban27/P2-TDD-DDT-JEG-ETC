using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace APITest.Controllers;

[TestClass]
public sealed class ProyectosControllerGetPorIdTests
{
    private ProyectosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        controller = new ProyectosController();
    }

    [TestMethod]
    public void GetPorId_IdExistente_DevuelveOkConDetalle()
    {
        // Act
        IActionResult respuesta = controller.Get(1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;
        ProyectoDetalle detalle = (ProyectoDetalle)resultadoOk.Value!;

        Assert.IsNotNull(detalle);
        Assert.AreEqual(1, detalle.IdProyecto);
        Assert.AreEqual("Proyecto test", detalle.Nombre);
        Assert.AreEqual("Este es un proyecto almacenado en la base de datos.", detalle.Descripcion);
        Assert.AreEqual("PT", detalle.Siglas);
        Assert.IsTrue(detalle.Activo);
        Assert.AreEqual("Planificado", detalle.Estado);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-100)]
    public void GetPorId_IdNoValido_DevuelveBadRequest(int idProyecto)
    {
        // Act
        IActionResult respuesta = controller.Get(idProyecto);

        // Assert 400
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    [TestMethod]
    public void GetPorId_IdInexistente_DevuelveNotFound()
    {
        // Act
        IActionResult respuesta = controller.Get(999);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }
}