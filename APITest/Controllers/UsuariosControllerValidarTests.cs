using API.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerValidarTests
{
    private UsuariosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        controller = new UsuariosController();
    }

    // DDT: mismo comportamiento con distintas entradas
    [TestMethod]
    [DataRow("uadmin", "Clave123!", StatusCodes.Status200OK)]
    [DataRow("UADMIN", "Clave123!", StatusCodes.Status200OK)]
    [DataRow("uadmin", "Incorrecta1!", StatusCodes.Status401Unauthorized)]
    [DataRow("noexiste", "Clave123!", StatusCodes.Status401Unauthorized)]
    [DataRow("", "Clave123!", StatusCodes.Status400BadRequest)]
    [DataRow("uadmin", "", StatusCodes.Status400BadRequest)]
    [DataRow(null, "Clave123!", StatusCodes.Status400BadRequest)]
    [DataRow("uadmin", null, StatusCodes.Status400BadRequest)]
    [DataRow("   ", "Clave123!", StatusCodes.Status400BadRequest)]
    public void Validar_Credenciales_DevuelveCodigoEsperado(
        string? login, string? password, int codigoEsperado)
    {
        IActionResult respuesta =
            controller.Validar(new ValidarCredencialesRequest(login, password));

        Assert.AreEqual(codigoEsperado, ObtenerCodigo(respuesta));
    }

    [TestMethod]
    public void Validar_PeticionNull_DevuelveBadRequest()
    {
        IActionResult respuesta = controller.Validar(null);

        Assert.AreEqual(StatusCodes.Status400BadRequest, ObtenerCodigo(respuesta));
    }

    [TestMethod]
    public void Validar_TresFallosSeguidos_BloqueaAunqueLaClaveSeaCorrecta()
    {
        var incorrecta = new ValidarCredencialesRequest("uadmin", "Incorrecta1!");
        controller.Validar(incorrecta);
        controller.Validar(incorrecta);
        controller.Validar(incorrecta);

        IActionResult respuesta =
            controller.Validar(new ValidarCredencialesRequest("uadmin", "Clave123!"));

        Assert.AreEqual(StatusCodes.Status401Unauthorized, ObtenerCodigo(respuesta));
    }

    private static int ObtenerCodigo(IActionResult respuesta)
    {
        var conCodigo = respuesta as IStatusCodeActionResult;
        Assert.IsNotNull(conCodigo, "La respuesta no tiene código de estado.");
        return conCodigo.StatusCode ?? 0;
    }
}