using API.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http.Json;

namespace APITest.Controllers;

[TestClass]
public class ProyectosControllerGetIntegrationTests
{
    private static WebApplicationFactory<Program> _factory = null!;

    [ClassInitialize]
    public static void InicializarClase(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [TestMethod]
    public async Task Get_SinFiltros_DevuelveOkConLosProyectos()
    {
        HttpClient cliente = _factory.CreateClient();

        HttpResponseMessage respuesta = await cliente.GetAsync("/api/proyectos");

        Assert.AreEqual(HttpStatusCode.OK, respuesta.StatusCode);

        List<ProyectoResumen>? proyectos =
            await respuesta.Content.ReadFromJsonAsync<List<ProyectoResumen>>();

        Assert.IsNotNull(proyectos);
        Assert.AreEqual(1, proyectos.Count);
        Assert.AreEqual(1, proyectos[0].IdProyecto);
        Assert.AreEqual("Proyecto test", proyectos[0].Nombre);
        Assert.AreEqual("PT", proyectos[0].Siglas);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}