using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http.Json;

namespace APITest.Controllers;

[TestClass]
public class UsuariosControllerCambiarPasswordIntegrationTests
{
    private static WebApplicationFactory<Program> _factory = null!;

    [ClassInitialize]
    public static void InicializarClase(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [TestMethod]
    public async Task CambiarPassword_JsonCorrecto_DevuelveNoContent()
    {
        HttpClient cliente = _factory.CreateClient();

        var peticion = new HttpRequestMessage(HttpMethod.Patch, "/api/usuarios/1/password")
        {
            Content = JsonContent.Create(new
            {
                passwordActual = "Clave123!",
                passwordNueva = "Nueva456!"
            })
        };

        HttpResponseMessage respuesta = await cliente.SendAsync(peticion);

        Assert.AreEqual(HttpStatusCode.NoContent, respuesta.StatusCode);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}