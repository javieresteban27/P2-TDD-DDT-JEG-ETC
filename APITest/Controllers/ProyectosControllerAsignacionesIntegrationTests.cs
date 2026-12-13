using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text;

namespace APITest.Controllers;

[TestClass]
public class ProyectosControllerAsignacionesIntegrationTests
{
    private static WebApplicationFactory<Program> _factory = null!;

    [ClassInitialize]
    public static void InicializarClase(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [TestMethod]
    [DataRow("POST", "/api/proyectos/1/usuarios", "{\"idUsuario\":1,\"idRol\":1}", HttpStatusCode.NotFound)]
    [DataRow("POST", "/api/proyectos/1/usuarios", "{\"idUsuario\":0,\"idRol\":1}", HttpStatusCode.BadRequest)]
    [DataRow("PUT", "/api/proyectos/1/usuarios/1/rol", "{\"idRol\":1}", HttpStatusCode.NotFound)]
    [DataRow("DELETE", "/api/proyectos/1/usuarios/1", null, HttpStatusCode.NotFound)]
    [DataRow("GET", "/api/proyectos/1/usuarios/1/acceso", null, HttpStatusCode.OK)]
    [DataRow("GET", "/api/proyectos/999/usuarios/1/acceso", null, HttpStatusCode.NotFound)]
    public async Task Peticion_DevuelveElCodigoHttpEsperado(
        string metodo, string url, string? json, HttpStatusCode esperado)
    {
        HttpClient cliente = _factory.CreateClient();
        var peticion = new HttpRequestMessage(new HttpMethod(metodo), url);

        if (json != null)
        {
            peticion.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage respuesta = await cliente.SendAsync(peticion);

        Assert.AreEqual(esperado, respuesta.StatusCode);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}