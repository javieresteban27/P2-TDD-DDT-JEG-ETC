using API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nucleo.Modelos;

namespace APITest.Controllers;

[TestClass]
public sealed class UsuariosControllerUnitTests
{

    private UsuariosController controller;

    [TestInitialize]
    public void Inicializar()
    {
        controller = new UsuariosController();
    }


    // =========================================================
    // POST - CREAR USUARIO
    // =========================================================

    [TestMethod]
    public void Post_UsuarioValido_DevuelveResultadoCorrecto()
    {
        // Arrange
        Usuario nuevoUsuario = new Usuario("pedro@ubu.es", "Pedro", "Renedo", "P@ssw0rd");

        // Act
        IActionResult respuesta = controller.Post(nuevoUsuario);

        // Assert 201
        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));

        CreatedAtActionResult resultado = (CreatedAtActionResult)respuesta;

        Usuario usuarioCreado = (Usuario)resultado.Value;

        Assert.IsNotNull(usuarioCreado);
        Assert.AreEqual(3, usuarioCreado.IdUsuario);
        Assert.AreEqual("Pedro", usuarioCreado.Nombre);
        Assert.AreEqual("Renedo", usuarioCreado.Apellidos);
        Assert.AreEqual("pedro@ubu.es", usuarioCreado.EMail);
    }


    // =========================================================
    // POST - CREAR USUARIO CON DATOS INVÁLIDOS (MISMO CORREO)
    // =========================================================

    [TestMethod]
    public void Post_UsuarioNoValido_DevuelveConflict()
    {
        // Arrange
        Usuario nuevoUsuario = new Usuario("pedro@ubu.es", "Pedro", "Sanchez", "P@ssw0rd");
        IActionResult respuesta = controller.Post(nuevoUsuario);

        nuevoUsuario = new Usuario("pedro@ubu.es", "Juan", "Pérex", "P@ssw0rd");
        // Act
        respuesta = controller.Post(nuevoUsuario);

        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));   
    }

    // =========================================================
    // POST - CREAR USUARIO CON DATOS INVÁLIDOS (NULL)
    // =========================================================

    [TestMethod]
    public void Post_UsuarioNull_DevuelveConflict()
    {
        // Arrange
        Usuario nuevoUsuario = null;

        // Act
        IActionResult respuesta = controller.Post(nuevoUsuario);

        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    // =========================================================
    // GET - OBTENER TODOS LOS USUARIOS
    // =========================================================

    [TestMethod]
    public void Get_SinFiltros_ExistenUsuarios_DevuelveOkConTodosLosUsuarios()
    {
        // Arrange
        // Datos contiene inicialmente dos usuarios:
        // Administrador y Tester.

        // Act
        IActionResult respuesta = controller.Get();

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;

        IEnumerable<Usuario> usuarios = (IEnumerable<Usuario>)resultadoOk.Value;

        Assert.IsNotNull(usuarios);
        Assert.AreEqual(2, usuarios.Count());

        /// Debieramos comprobar todos los atributos de al menos un usuario, 
        /// pero por simplicidad solo comprobamos al leer un usuario por id.
    }


    // =========================================================
    // GET - OBTENER USUARIO POR ID
    // =========================================================

    [TestMethod]
    public void Get_IdExistente_DevuelveOkConUsuario()
    {
        // Arrange
        int idUsuario = 1;

        // Act
        IActionResult respuesta = controller.Get(idUsuario);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;

        Usuario usuario = (Usuario)resultadoOk.Value;

        Assert.IsNotNull(usuario);

        Assert.AreEqual(1, usuario.IdUsuario);
        Assert.AreEqual("Administrador", usuario.Nombre);
        Assert.AreEqual("Sistema General", usuario.Apellidos);
        Assert.AreEqual("uadmin@ubu.es", usuario.EMail);

        Assert.IsFalse(usuario.EsAdministrador);
        Assert.IsFalse(usuario.EsGestor);
        Assert.IsTrue(usuario.EsUsuario);
        Assert.IsTrue(usuario.Activa);

        Assert.AreEqual(0, usuario.IntentosErroneos);

        Assert.AreEqual(DateTime.MinValue, usuario.FechaUltimoAcceso);
        Assert.AreEqual(DateTime.MinValue, usuario.BloquearAccesoHasta);
        Assert.AreEqual(DateTime.MinValue, usuario.UltimoCambioPassword);

        Assert.IsTrue(usuario.TieneCredencialesConfiguradas);

        Assert.AreEqual(0, usuario.ListaPasswordsCount);
    }

    // =========================================================
    // GET - USUARIO INEXISTENTE
    // =========================================================

    [TestMethod]
    public void Get_IdInexistente_DevuelveNotFound()
    {
        // Arrange
        int idUsuario = 999;

        // Act
        IActionResult respuesta = controller.Get(idUsuario);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }
}

