using API.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerCambiarPasswordTests
{
    private UsuariosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        controller = new UsuariosController();
    }

    // DDT 1: contraseñas nuevas que incumplen las reglas -> 400
    [TestMethod]
    [DataRow("Ab1!")]            // demasiado corta
    [DataRow("clave456!")]       // sin mayúscula
    [DataRow("CLAVE456!")]       // sin minúscula
    [DataRow("ClaveNueva!")]     // sin dígito
    [DataRow("ClaveNueva4")]     // sin carácter especial
    public void CambiarPassword_NuevaNoCumpleReglas_DevuelveBadRequest(string nueva)
    {
        IActionResult respuesta = controller.CambiarPassword(
            1, new CambiarPasswordRequest("Clave123!", nueva));

        Assert.AreEqual(StatusCodes.Status400BadRequest, ObtenerCodigo(respuesta));
    }

    // DDT 2: combinaciones de entrada -> código esperado
    [TestMethod]
    [DataRow(1, "Clave123!", "", StatusCodes.Status400BadRequest)]
    [DataRow(1, "Clave123!", null, StatusCodes.Status400BadRequest)]
    [DataRow(1, "", "Nueva456!", StatusCodes.Status400BadRequest)]
    [DataRow(1, null, "Nueva456!", StatusCodes.Status400BadRequest)]
    [DataRow(0, "Clave123!", "Nueva456!", StatusCodes.Status400BadRequest)]
    [DataRow(-1, "Clave123!", "Nueva456!", StatusCodes.Status400BadRequest)]
    [DataRow(999, "Clave123!", "Nueva456!", StatusCodes.Status404NotFound)]
    [DataRow(1, "Incorrecta1!", "Nueva456!", StatusCodes.Status409Conflict)]
    [DataRow(1, "Clave123!", "Clave123!", StatusCodes.Status409Conflict)]
    public void CambiarPassword_Entradas_DevuelveCodigoEsperado(
        int id, string? actual, string? nueva, int codigoEsperado)
    {
        IActionResult respuesta = controller.CambiarPassword(
            id, new CambiarPasswordRequest(actual, nueva));

        Assert.AreEqual(codigoEsperado, ObtenerCodigo(respuesta));
    }

    [TestMethod]
    public void CambiarPassword_PeticionNull_DevuelveBadRequest()
    {
        IActionResult respuesta = controller.CambiarPassword(1, null);

        Assert.AreEqual(StatusCodes.Status400BadRequest, ObtenerCodigo(respuesta));
    }

    [TestMethod]
    public void CambiarPassword_Correcto_DevuelveNoContentYLaNuevaClaveFunciona()
    {
        IActionResult respuesta = controller.CambiarPassword(
            1, new CambiarPasswordRequest("Clave123!", "Nueva456!"));

        Assert.AreEqual(StatusCodes.Status204NoContent, ObtenerCodigo(respuesta));

        IActionResult conNueva =
            controller.Validar(new ValidarCredencialesRequest("uadmin", "Nueva456!"));
        IActionResult conAntigua =
            controller.Validar(new ValidarCredencialesRequest("uadmin", "Clave123!"));

        Assert.AreEqual(StatusCodes.Status200OK, ObtenerCodigo(conNueva));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ObtenerCodigo(conAntigua));
    }

    [TestMethod]
    public void CambiarPassword_ReutilizaClaveAnterior_DevuelveConflict()
    {
        controller.CambiarPassword(
            1, new CambiarPasswordRequest("Clave123!", "Nueva456!"));

        IActionResult respuesta = controller.CambiarPassword(
            1, new CambiarPasswordRequest("Nueva456!", "Clave123!"));

        Assert.AreEqual(StatusCodes.Status409Conflict, ObtenerCodigo(respuesta));
    }

    [TestMethod]
    public void CambiarPassword_CuentaBloqueada_DevuelveConflictAunqueLaActualSeaCorrecta()
    {
        var incorrecta = new CambiarPasswordRequest("Incorrecta1!", "Nueva456!");
        controller.CambiarPassword(1, incorrecta);
        controller.CambiarPassword(1, incorrecta);
        controller.CambiarPassword(1, incorrecta);

        IActionResult respuesta = controller.CambiarPassword(
            1, new CambiarPasswordRequest("Clave123!", "Nueva456!"));

        Assert.AreEqual(StatusCodes.Status409Conflict, ObtenerCodigo(respuesta));
    }

    private static int ObtenerCodigo(IActionResult respuesta)
    {
        var conCodigo = respuesta as IStatusCodeActionResult;
        Assert.IsNotNull(conCodigo, "La respuesta no tiene código de estado.");
        return conCodigo.StatusCode ?? 0;
    }
}