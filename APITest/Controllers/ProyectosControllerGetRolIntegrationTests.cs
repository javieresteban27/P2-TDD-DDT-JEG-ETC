using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;

namespace APITest.Controllers;

[TestClass]
public class ProyectosControllerGetRolIntegrationTests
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
    [DataRow("1", "1", HttpStatusCode.NotFound)]    // sin asignaciones en los datos iniciales
    [DataRow("0", "1", HttpStatusCode.BadRequest)]
    [DataRow("1", "0", HttpStatusCode.BadRequest)]
    [DataRow("abc", "1", HttpStatusCode.BadRequest)]
    [DataRow("1", "abc", HttpStatusCode.BadRequest)]
    public async Task GetRol_DevuelveElCodigoHttpEsperado(string idProyecto, string idUsuario, HttpStatusCode esperado)
    {
        // Act
        HttpResponseMessage respuesta = await _client.GetAsync(
            $"/api/proyectos/{idProyecto}/usuarios/{idUsuario}/rol");

        // Assert
        Assert.AreEqual(esperado, respuesta.StatusCode);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}