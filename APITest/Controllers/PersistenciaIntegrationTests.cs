using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace APITest.Controllers;

[TestClass]
public class PersistenciaIntegrationTests
{
    [TestMethod]
    [DataRow("/api/usuarios/2")]
    [DataRow("/api/proyectos/1/usuarios/2/acceso")]
    public async Task Delete_YDespuesConsultar_DevuelveNotFound(string consultaUrl)
    {
        // Una aplicación nueva por caso, para que no compartan datos
        using var factory = new WebApplicationFactory<Program>();
        HttpClient cliente = factory.CreateClient();

        HttpResponseMessage borrado = await cliente.DeleteAsync("/api/usuarios/2");
        HttpResponseMessage consulta = await cliente.GetAsync(consultaUrl);

        Assert.AreEqual(HttpStatusCode.NoContent, borrado.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, consulta.StatusCode);
    }
}