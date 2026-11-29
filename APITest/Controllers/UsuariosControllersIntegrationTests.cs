using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nucleo.Modelos;
using System.Net;
using System.Net.Http.Json;

namespace APITest.Controllers;

[TestClass]
public class UsuariosControllerIntegrationTest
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
    public async Task Get_SinFiltros_ExistenUsuarios_DevuelveOkConTodosLosUsuario()
    {
        {
            // Act
            HttpResponseMessage respuesta = await _client.GetAsync("/api/usuarios");

            // Assert
            Assert.AreEqual(HttpStatusCode.OK,respuesta.StatusCode);

            List<Usuario>? usuarios = await respuesta.Content.ReadFromJsonAsync<List<Usuario>>();

            Console.WriteLine(respuesta.Content.ReadAsStringAsync().Result);
            Assert.IsNotNull(usuarios);
            Assert.AreEqual(2, usuarios.Count);

            Assert.IsTrue(usuarios.Any(u => u.IdUsuario == 1));

            Assert.IsTrue(usuarios.Any(u => u.IdUsuario == 2));
        }
    }

    [ClassCleanup]
    public static void FinalizarClase()
    {
        _factory.Dispose();
    }
}