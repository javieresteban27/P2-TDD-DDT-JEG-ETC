using API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Nucleo.Modelos;

namespace APITest.Controllers;

// Datos comunes: roles 2 y 3, y el usuario 1 asignado al proyecto 1 con el rol 2
public abstract class AsignacionesTestsBase
{
    protected Datos datos = null!;
    protected ProyectosController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        datos = new Datos();
        datos.GuardarRol(new Rol { Id = 2, Nombre = "Gestor" });
        datos.GuardarRol(new Rol { Id = 3, Nombre = "Lector" });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });
        controller = new ProyectosController(datos);
    }

    protected static int? Codigo(IActionResult respuesta)
        => (respuesta as IStatusCodeActionResult)?.StatusCode;
}

// Ciclo 27: DDT con datos importados de un CSV
[TestClass]
public sealed class ProyectosControllerAsignarTests : AsignacionesTestsBase
{
    public static IEnumerable<(int, int, int, int)> LeerCasosCsv() =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "casos-asignacion.csv"))
            .Skip(1)
            .Where(linea => !string.IsNullOrWhiteSpace(linea))
            .Select(linea => linea.Split(','))
            .Select(c => (int.Parse(c[0]), int.Parse(c[1]), int.Parse(c[2]), int.Parse(c[3])));

    [TestMethod]
    [DynamicData(nameof(LeerCasosCsv))]
    public void AsignarUsuario_CasosDelCsv_DevuelveElCodigoEsperado(
        int idProyecto, int idUsuario, int idRol, int esperado)
    {
        IActionResult respuesta = controller.AsignarUsuario(idProyecto, new AsignarUsuarioRequest(idUsuario, idRol));

        Assert.AreEqual(esperado, Codigo(respuesta));
    }

    [TestMethod]
    public void AsignarUsuario_Valido_GuardaLaAsignacionYApuntaAlRol()
    {
        IActionResult respuesta = controller.AsignarUsuario(1, new AsignarUsuarioRequest(2, 3));

        Assert.IsInstanceOfType<CreatedAtActionResult>(respuesta);
        var creado = (CreatedAtActionResult)respuesta;
        Assert.AreEqual("GetRol", creado.ActionName);
        Assert.AreEqual(new AsignacionResumen(1, 2, 3), creado.Value);
        Assert.AreEqual(3, datos.LeerAsignacion(1, 2)!.IdRol);
    }

    [TestMethod]
    public void AsignarUsuario_CuerpoNull_DevuelveBadRequest()
    {
        Assert.AreEqual(StatusCodes.Status400BadRequest, Codigo(controller.AsignarUsuario(1, null)));
    }
}

// Ciclo 28
[TestClass]
public sealed class ProyectosControllerModificarRolTests : AsignacionesTestsBase
{
    [TestMethod]
    public void ModificarRol_Valido_DevuelveNoContentYCambiaElRol()
    {
        IActionResult respuesta = controller.ModificarRol(1, 1, new ModificarRolRequest(3));

        Assert.AreEqual(StatusCodes.Status204NoContent, Codigo(respuesta));
        Assert.AreEqual(3, datos.LeerAsignacion(1, 1)!.IdRol);
    }

    [TestMethod]
    [DataRow(0, 1, 3, StatusCodes.Status400BadRequest)]
    [DataRow(1, 0, 3, StatusCodes.Status400BadRequest)]
    [DataRow(1, 1, 0, StatusCodes.Status400BadRequest)]
    [DataRow(999, 1, 3, StatusCodes.Status404NotFound)]
    [DataRow(1, 999, 3, StatusCodes.Status404NotFound)]
    [DataRow(1, 2, 3, StatusCodes.Status404NotFound)]   // sin asignación
    [DataRow(1, 1, 99, StatusCodes.Status404NotFound)]  // rol inexistente
    public void ModificarRol_NoValido_DevuelveElCodigoEsperado(
        int idProyecto, int idUsuario, int idRol, int esperado)
    {
        IActionResult respuesta = controller.ModificarRol(idProyecto, idUsuario, new ModificarRolRequest(idRol));

        Assert.AreEqual(esperado, Codigo(respuesta));
    }

    [TestMethod]
    public void ModificarRol_CuerpoNull_DevuelveBadRequest()
    {
        Assert.AreEqual(StatusCodes.Status400BadRequest, Codigo(controller.ModificarRol(1, 1, null)));
    }
}

// Ciclo 29
[TestClass]
public sealed class ProyectosControllerQuitarUsuarioTests : AsignacionesTestsBase
{
    [TestMethod]
    public void QuitarUsuario_Asignado_DevuelveNoContentYConservaElUsuario()
    {
        IActionResult respuesta = controller.QuitarUsuario(1, 1);

        Assert.AreEqual(StatusCodes.Status204NoContent, Codigo(respuesta));
        Assert.IsNull(datos.LeerAsignacion(1, 1));
        Assert.IsNotNull(datos.LeerUsuario(1));
    }

    [TestMethod]
    [DataRow(0, 1, StatusCodes.Status400BadRequest)]
    [DataRow(1, 0, StatusCodes.Status400BadRequest)]
    [DataRow(999, 1, StatusCodes.Status404NotFound)]
    [DataRow(1, 999, StatusCodes.Status404NotFound)]
    [DataRow(1, 2, StatusCodes.Status404NotFound)]
    public void QuitarUsuario_NoValido_DevuelveElCodigoEsperado(int idProyecto, int idUsuario, int esperado)
    {
        Assert.AreEqual(esperado, Codigo(controller.QuitarUsuario(idProyecto, idUsuario)));
    }
}

// Ciclo 30
[TestClass]
public sealed class ProyectosControllerAccesoTests : AsignacionesTestsBase
{
    [TestMethod]
    [DataRow(1, true)]   // asignado
    [DataRow(2, false)]  // sin asignación
    public void GetAcceso_UsuarioExistente_DevuelveOkConElResultado(int idUsuario, bool esperado)
    {
        IActionResult respuesta = controller.GetAcceso(1, idUsuario);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var acceso = (AccesoResumen)((OkObjectResult)respuesta).Value!;
        Assert.AreEqual(esperado, acceso.TieneAcceso);
    }

    [TestMethod]
    [DataRow(0, 1, StatusCodes.Status400BadRequest)]
    [DataRow(1, 0, StatusCodes.Status400BadRequest)]
    [DataRow(999, 1, StatusCodes.Status404NotFound)]
    [DataRow(1, 999, StatusCodes.Status404NotFound)]
    public void GetAcceso_NoValido_DevuelveElCodigoEsperado(int idProyecto, int idUsuario, int esperado)
    {
        Assert.AreEqual(esperado, Codigo(controller.GetAcceso(idProyecto, idUsuario)));
    }
}