using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;

namespace APITest.Controllers;

[TestClass]
public class ProyectosControllerGetUsuariosIntegrationTests
{
    private static WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [ClassInitialize]
    public static void InicializarClase(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [TestInitialize]
    public void InicializarTest()
    {
        _client = _factory.CreateClient();
    }

    [TestMethod]
    [DataRow("1", HttpStatusCode.OK)]
    [DataRow("999", HttpStatusCode.NotFound)]
    [DataRow("0", HttpStatusCode.BadRequest)]
    [DataRow("abc", HttpStatusCode.BadRequest)]
    public async Task GetUsuarios_DevuelveElCodigoHttpEsperado(string id, HttpStatusCode esperado)
    {
        // Act
        HttpResponseMessage respuesta = await _client.GetAsync($"/api/proyectos/{id}/usuarios");

        // Assert
        Assert.AreEqual(esperado, respuesta.StatusCode);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}