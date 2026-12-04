using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http.Json;

namespace APITest.Controllers;

[TestClass]
public class UsuariosControllerValidarIntegrationTests
{
    private static WebApplicationFactory<Program> _factory = null!;

    [ClassInitialize]
    public static void InicializarClase(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [TestMethod]
    public async Task Validar_JsonConCredencialesCorrectas_DevuelveOk()
    {
        HttpClient cliente = _factory.CreateClient();

        HttpResponseMessage respuesta = await cliente.PostAsJsonAsync(
            "/api/usuarios/validar",
            new { login = "uadmin", password = "Clave123!" });

        Assert.AreEqual(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}