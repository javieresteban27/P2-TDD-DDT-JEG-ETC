using BackEnd;
using Nucleo.Modelos;

namespace Nucleo.Tests;

[TestClass]
public class DatosTests
{
    [TestMethod]
    public void Constructor_CreaUsuariosDePruebaYUnProyecto()
    {
        var datos = new Datos();

        Assert.AreEqual(2, datos.Usuarios.Count);
        Assert.AreEqual(0, datos.Roles.Count);
        Assert.AreEqual(1, datos.Proyectos.Count);
        Assert.AreEqual(0, datos.Logs.Count);

        Usuario administrador = datos.LeerUsuario(1)!;
        Assert.IsNotNull(administrador);
        Assert.AreEqual("Administrador", administrador.Nombre);
        Assert.AreEqual("Sistema General", administrador.Apellidos);
        Assert.AreEqual("uadmin@ubu.es", administrador.Mail);
        Assert.AreSame(administrador, datos.LeerUsuario("UADMIN@UBU.ES"));

        Usuario tester = datos.LeerUsuario(2)!;
        Assert.IsNotNull(tester);
        Assert.AreEqual("Tester", tester.Nombre);
    }

    [TestMethod]
    public void GuardarUsuario_SinIdAsignaIdsDisponiblesYRegistraLaOperacion()
    {
        var datos = new Datos();
        var primero = CrearUsuario(-1, "ana@example.com");
        var segundo = CrearUsuario(-1, "bea@example.com");

        Usuario? guardadoPrimero = datos.GuardarUsuario(primero);
        Usuario? guardadoSegundo = datos.GuardarUsuario(segundo);

        Assert.AreSame(primero, guardadoPrimero);
        Assert.AreEqual(3, primero.IdUsuario);
        Assert.AreEqual(4, segundo.IdUsuario);
        Assert.AreSame(primero, datos.LeerUsuario(3)); Assert.AreSame(segundo, datos.LeerUsuario("BEA@example.com"));
        Assert.AreEqual("Usuario añadido: ana@example.com", datos.Logs[0].Mensaje);
        Assert.AreEqual("Usuario añadido: bea@example.com", datos.Logs[1].Mensaje);
    }

    [TestMethod]
    public void GuardarUsuario_ActualizaYAvanzaElSiguienteId()
    {
        var datos = new Datos();
        var usuarioExistente = CrearUsuario(10, "ana@example.com");

        datos.GuardarUsuario(usuarioExistente);

        var actualizado = CrearUsuario(10, "nueva@example.com");
        datos.GuardarUsuario(actualizado);

        var nuevo = CrearUsuario(-1, "bea@example.com");
        datos.GuardarUsuario(nuevo);

        Assert.AreSame(actualizado, datos.LeerUsuario(10));
        Assert.AreEqual(11, nuevo.IdUsuario);
        Assert.AreEqual("Usuario actualizado: ana@example.com", datos.Logs[0].Mensaje);
        Assert.AreEqual("Usuario actualizado: nueva@example.com", datos.Logs[1].Mensaje);
        Assert.AreEqual("Usuario añadido: bea@example.com", datos.Logs[2].Mensaje);
    }

    [TestMethod]
    public void EliminarUsuario_EliminaYRegistraLaOperacion()
    {
        var datos = new Datos();
        var usuario = CrearUsuario(10, "ana@example.com");
        datos.GuardarUsuario(usuario);

        Usuario? eliminado = datos.EliminarUsuario(10);

        Assert.AreSame(usuario, eliminado);
        Assert.IsNull(datos.LeerUsuario(10));
        Assert.IsNull(datos.LeerUsuario("ana@example.com"));
        Assert.AreEqual("Usuario eliminado: ana@example.com", datos.Logs[1].Mensaje);
        Assert.IsNull(datos.EliminarUsuario(10));
    }

    [TestMethod]
    public void Rol_PermiteGuardarBuscarActualizarYEliminar()
    {
        var datos = new Datos();
        var rol = new Rol { Id = 10, Nombre = "Lector" };

        datos.GuardarRol(rol);

        Assert.AreSame(rol, datos.LeerRol(10));
        Assert.AreEqual("Rol actualizado: Lector", datos.Logs[0].Mensaje);

        var actualizado = new Rol { Id = 10, Nombre = "Editor" };
        datos.GuardarRol(actualizado);

        Assert.AreSame(actualizado, datos.LeerRol(10));
        Assert.AreEqual("Rol actualizado: Editor", datos.Logs[1].Mensaje);

        var siguiente = new Rol { Nombre = "Administrador" };
        datos.GuardarRol(siguiente);

        Assert.AreEqual(11, siguiente.Id);
        Assert.AreSame(siguiente, datos.LeerRol(11));
        Assert.AreEqual("Rol añadido: Administrador", datos.Logs[2].Mensaje);

        Rol? eliminado = datos.EliminarRol(10);

        Assert.AreSame(actualizado, eliminado);
        Assert.IsNull(datos.LeerRol(10));
        Assert.AreEqual("Rol eliminado: Editor", datos.Logs[3].Mensaje);
        Assert.IsNull(datos.EliminarRol(10));
        Assert.IsNull(datos.LeerRol(999));
    }

    [TestMethod]
    public void Proyecto_PermiteGuardarBuscarActualizarYEliminar()
    {
        var datos = new Datos();
        var proyecto = new Proyecto { Id = 10, Nombre = "Proyecto A" };

        datos.GuardarProyecto(proyecto);

        Assert.AreSame(proyecto, datos.LeerProyecto(10));
        Assert.AreEqual("Proyecto actualizado: Proyecto A", datos.Logs[0].Mensaje);

        var actualizado = new Proyecto
        {
            Id = 10,
            Nombre = "Proyecto actualizado"
        };
        datos.GuardarProyecto(actualizado);

        Assert.AreSame(actualizado, datos.LeerProyecto(10));
        Assert.AreEqual(
            "Proyecto actualizado: Proyecto actualizado",
            datos.Logs[1].Mensaje);

        var siguiente = new Proyecto { Nombre = "Proyecto B" };
        datos.GuardarProyecto(siguiente);

        Assert.AreEqual(11, siguiente.Id);
        Assert.AreSame(siguiente, datos.LeerProyecto(11));
        Assert.AreEqual("Proyecto añadido: Proyecto B", datos.Logs[2].Mensaje);

        Proyecto? eliminado = datos.EliminarProyecto(10);

        Assert.AreSame(actualizado, eliminado);
        Assert.IsNull(datos.LeerProyecto(10));
        Assert.AreEqual("Proyecto eliminado: Proyecto actualizado", datos.Logs[3].Mensaje);
        Assert.IsNull(datos.EliminarProyecto(10));
        Assert.IsNull(datos.LeerProyecto(999));
    }

    [TestMethod]
    public void AgregarLogYLimpiarLog_DevuelveLaCantidadEliminada()
    {
        var datos = new Datos();
        var primero = new EntradaLog("Primero");
        var segundo = new EntradaLog("Segundo");

        datos.AgregarLog(primero);
        datos.AgregarLog(segundo);

        Assert.AreSame(primero, datos.Logs[0]);
        Assert.AreSame(segundo, datos.Logs[1]);
        Assert.AreEqual(2, datos.LimpiarLog());
        Assert.AreEqual(0, datos.Logs.Count);
        Assert.AreEqual(0, datos.LimpiarLog());
    }

    [TestMethod]
    public void Reiniciar_VaciaLosDatosYRestableceLosIds()
    {
        var datos = new Datos();

        datos.GuardarUsuario(CrearUsuario(5, "ana@example.com"));
        datos.GuardarRol(new Rol { Id = 5, Nombre = "Administrador" });
        datos.GuardarProyecto(new Proyecto { Id = 5, Nombre = "Proyecto A" });
        datos.AgregarLog(new EntradaLog("Log adicional"));

        datos.Reiniciar();

        Assert.AreEqual(0, datos.Usuarios.Count);
        Assert.AreEqual(0, datos.Roles.Count);
        Assert.AreEqual(0, datos.Proyectos.Count);
        Assert.AreEqual(0, datos.Logs.Count);

        Assert.AreEqual(
            1,
            datos.GuardarUsuario(CrearUsuario(-1, "reinicio@example.com"))!.IdUsuario);
        Assert.AreEqual(
            1,
            datos.GuardarRol(new Rol { Nombre = "Nuevo rol" })!.Id);
        Assert.AreEqual(
            1,
            datos.GuardarProyecto(new Proyecto { Nombre = "Nuevo proyecto" })!.Id);
    }

    [TestMethod]
    public void LeerUsuarios_DevuelveTodosLosUsuarios()
    {
        var datos = new Datos();
        int usuariosIniciales = datos.Usuarios.Count;
        datos.GuardarUsuario(CrearUsuario(-1, "ana@example.com"));

        List<Usuario> usuarios = datos.LeerUsuarios().ToList();

        Assert.AreEqual(usuariosIniciales + 1, usuarios.Count);
        Assert.IsTrue(usuarios.Any(u => u.Mail == "ana@example.com"));
    }

    [TestMethod]
    public void GuardarUsuario_UsuarioNull_LanzaArgumentNullException()
    {
        var datos = new Datos();

        Assert.ThrowsExactly<ArgumentNullException>(
            () => datos.GuardarUsuario(null!));
    }

    [TestMethod]
    public void GuardarUsuario_CorreoDuplicado_LanzaArgumentException()
    {
        var datos = new Datos();
        datos.GuardarUsuario(CrearUsuario(-1, "ana@example.com"));

        Assert.ThrowsExactly<ArgumentException>(
            () => datos.GuardarUsuario(CrearUsuario(-1, "ANA@example.com")));
    }

    [TestMethod]
    public void GuardarUsuario_IdCero_SeTrataComoUsuarioNuevo()
    {
        var datos = new Datos();
        var usuario = CrearUsuario(0, "ana@example.com");

        datos.GuardarUsuario(usuario);

        Assert.AreEqual(3, usuario.IdUsuario);
        Assert.AreSame(usuario, datos.LeerUsuario(3));
    }

    [TestMethod]
    [DataRow(null, null, 4)]
    [DataRow("Ana", null, 1)]
    [DataRow("ana", null, 1)]
    [DataRow("Tester", null, 1)]
    [DataRow("Xyz", null, 0)]
    [DataRow(null, true, 3)]
    [DataRow(null, false, 1)]
    [DataRow("Beatriz", true, 0)]
    [DataRow("Beatriz", false, 1)]
    public void LeerUsuarios_ConFiltros_DevuelveLosUsuariosEsperados(
    string? nombre, bool? activo, int esperados)
    {
        var datos = new Datos();

        var ana = CrearUsuario(-1, "ana@example.com");
        ana.Nombre = "Ana";
        datos.GuardarUsuario(ana);

        var beatriz = CrearUsuario(-1, "beatriz@example.com");
        beatriz.Nombre = "Beatriz";
        beatriz.Activa = false;
        datos.GuardarUsuario(beatriz);

        List<Usuario> usuarios = datos.LeerUsuarios(nombre, activo).ToList();

        Assert.AreEqual(esperados, usuarios.Count);
    }

    [TestMethod]
    public void ModificarUsuario_Existente_ActualizaLosDatosConservaPasswordYRegistraLog()
    {
        var datos = new Datos();
        string hashOriginal = datos.LeerUsuario(1)!.Password.Hash;
        var cambios = CrearUsuario(0, "nuevo@ubu.es");
        cambios.Nombre = "Nuevo";

        Usuario? modificado = datos.ModificarUsuario(1, cambios);

        Assert.IsNotNull(modificado);
        Assert.AreEqual("Nuevo", modificado.Nombre);
        Assert.AreEqual("nuevo@ubu.es", modificado.Mail);
        Assert.AreEqual(hashOriginal, modificado.Password.Hash);
        Assert.AreSame(modificado, datos.LeerUsuario(1));
        Assert.AreEqual("Usuario actualizado: nuevo@ubu.es", datos.Logs[0].Mensaje);
    }

    [TestMethod]
    public void ModificarUsuario_Inexistente_DevuelveNullYNoRegistraLog()
    {
        var datos = new Datos();

        Usuario? resultado = datos.ModificarUsuario(999, CrearUsuario(0, "nuevo@ubu.es"));

        Assert.IsNull(resultado);
        Assert.AreEqual(0, datos.Logs.Count);
    }

    [TestMethod]
    public void ModificarUsuario_CorreoDeOtroUsuario_LanzaArgumentException()
    {
        var datos = new Datos();

        Assert.ThrowsExactly<ArgumentException>(
            () => datos.ModificarUsuario(1, CrearUsuario(0, "UTESTER@ubu.es")));
    }

    [TestMethod]
    public void ModificarUsuario_ConservandoSuPropioCorreo_NoLanzaExcepcion()
    {
        var datos = new Datos();

        Usuario? modificado = datos.ModificarUsuario(1, CrearUsuario(0, "UADMIN@ubu.es"));

        Assert.IsNotNull(modificado);
    }

    [TestMethod]
    [DataRow("uadmin", 1)]
    [DataRow("UTESTER", 2)]
    [DataRow("noexiste", null)]
    [DataRow("", null)]
    [DataRow(null, null)]
    public void LeerUsuarioPorLogin_DevuelveElUsuarioEsperado(string? login, int? idEsperado)
    {
        var datos = new Datos();

        Usuario? usuario = datos.LeerUsuarioPorLogin(login);

        Assert.AreEqual(idEsperado, usuario?.IdUsuario);
    }

    private static Usuario CrearUsuario(int id, string correo)
    {
        return new Usuario
        {
            IdUsuario = id,
            Nombre_usuario = "Usuario de prueba",
            Nombre = "Usuario",
            Apellidos = "de prueba",
            Mail = correo
        };
    }
}

[TestClass]
public class DatosLeerProyectosTests
{
    [TestMethod]
    public void LeerProyectos_DatosIniciales_DevuelveElProyectoDePrueba()
    {
        var datos = new Datos();

        List<Proyecto> proyectos = datos.LeerProyectos().ToList();

        Assert.AreEqual(1, proyectos.Count);
        Assert.AreEqual(1, proyectos[0].Id);
        Assert.AreEqual("Proyecto test", proyectos[0].Nombre);
        Assert.AreEqual("PT", proyectos[0].Siglas);
    }

    [TestMethod]
    public void LeerProyectos_TrasGuardarOtro_DevuelveAmbos()
    {
        var datos = new Datos();
        datos.GuardarProyecto(new Proyecto { Id = 2, Nombre = "Proyecto B" });

        List<Proyecto> proyectos = datos.LeerProyectos().ToList();

        Assert.AreEqual(2, proyectos.Count);
        Assert.IsTrue(proyectos.Any(p => p.Id == 1 && p.Nombre == "Proyecto test"));
        Assert.IsTrue(proyectos.Any(p => p.Id == 2 && p.Nombre == "Proyecto B"));
    }

    [TestMethod]
    public void LeerProyectos_SinProyectos_DevuelveColeccionVacia()
    {
        var datos = new Datos();
        datos.Reiniciar();

        IEnumerable<Proyecto> proyectos = datos.LeerProyectos();

        Assert.IsNotNull(proyectos);
        Assert.AreEqual(0, proyectos.Count());
    }
}

[TestClass]
public class DatosAsignacionesTests
{
    [TestMethod]
    public void GuardarAsignacion_AnadeLaAsignacionYLaDevuelve()
    {
        var datos = new Datos();
        var asignacion = new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 1 };

        AsignacionProyecto? guardada = datos.GuardarAsignacion(asignacion);

        Assert.AreSame(asignacion, guardada);
        Assert.AreEqual(1, datos.Asignaciones.Count);
        Assert.AreSame(asignacion, datos.Asignaciones[0]);
    }

    [TestMethod]
    public void LeerUsuariosDeProyecto_VariosUsuarios_DevuelveTodosLosAsignados()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 1 });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 2, IdRol = 2 });

        List<Usuario> usuarios = datos.LeerUsuariosDeProyecto(1).ToList();

        Assert.AreEqual(2, usuarios.Count);
        Assert.IsTrue(usuarios.Any(u => u.IdUsuario == 1));
        Assert.IsTrue(usuarios.Any(u => u.IdUsuario == 2));
    }

    [TestMethod]
    public void LeerUsuariosDeProyecto_AsignacionesDeOtroProyecto_NoLasIncluye()
    {
        var datos = new Datos();
        // Id explícito: con Id <= 0 GuardarProyecto asigna -1 (fallo latente, Bloque 3).
        datos.GuardarProyecto(new Proyecto { Id = 2, Nombre = "Proyecto B" });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 1 });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 2, IdUsuario = 2, IdRol = 1 });

        List<Usuario> usuarios = datos.LeerUsuariosDeProyecto(1).ToList();

        Assert.AreEqual(1, usuarios.Count);
        Assert.AreSame(datos.LeerUsuario(1), usuarios[0]);
    }

    [TestMethod]
    [DataRow(1)]   // el proyecto existe pero no tiene asignaciones
    [DataRow(999)] // el proyecto no existe
    public void LeerUsuariosDeProyecto_SinAsignaciones_DevuelveListaVacia(int idProyecto)
    {
        var datos = new Datos();

        List<Usuario> usuarios = datos.LeerUsuariosDeProyecto(idProyecto).ToList();

        Assert.AreEqual(0, usuarios.Count);
    }

    [TestMethod]
    public void Reiniciar_VaciaLasAsignaciones()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 1 });

        datos.Reiniciar();

        Assert.AreEqual(0, datos.Asignaciones.Count);
    }

    [TestMethod]
    public void LeerAsignacion_AsignacionExistente_DevuelveLaAsignacion()
    {
        var datos = new Datos();
        datos.GuardarProyecto(new Proyecto { Id = 2, Nombre = "Proyecto B" });
        var asignacion = new AsignacionProyecto { IdProyecto = 2, IdUsuario = 1, IdRol = 3 };
        datos.GuardarAsignacion(asignacion);

        AsignacionProyecto? resultado = datos.LeerAsignacion(2, 1);

        Assert.AreSame(asignacion, resultado);
    }

    [TestMethod]
    [DataRow(1, 1)]     // el usuario solo está asignado a otro proyecto
    [DataRow(2, 2)]     // el proyecto tiene asignaciones, pero de otro usuario
    [DataRow(999, 1)]   // el proyecto no existe
    [DataRow(2, 999)]   // el usuario no existe
    public void LeerAsignacion_SinAsignacion_DevuelveNull(int idProyecto, int idUsuario)
    {
        var datos = new Datos();
        datos.GuardarProyecto(new Proyecto { Id = 2, Nombre = "Proyecto B" });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 2, IdUsuario = 1, IdRol = 3 });

        AsignacionProyecto? resultado = datos.LeerAsignacion(idProyecto, idUsuario);

        Assert.IsNull(resultado);
    }
}

[TestClass]
public class DatosIdsTests
{
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-100)]
    public void GuardarProyecto_SinIdValido_AsignaElSiguienteIdLibre(int idInicial)
    {
        var datos = new Datos();
        var proyecto = new Proyecto { Id = idInicial, Nombre = "Proyecto B" };

        datos.GuardarProyecto(proyecto);

        // El Id 1 ya lo usa el proyecto de prueba
        Assert.AreEqual(2, proyecto.Id);
        Assert.AreSame(proyecto, datos.LeerProyecto(2));
    }

    [TestMethod]
    public void GuardarRol_SinId_AsignaIdsPositivosConsecutivos()
    {
        var datos = new Datos();
        var primero = new Rol { Nombre = "Gestor" };
        var segundo = new Rol { Nombre = "Lector" };

        datos.GuardarRol(primero);
        datos.GuardarRol(segundo);

        Assert.AreEqual(1, primero.Id);
        Assert.AreEqual(2, segundo.Id);
    }
}

[TestClass]
public class DatosUnRolPorProyectoTests
{
    [TestMethod]
    [DataRow(2)] // mismo rol
    [DataRow(3)] // otro rol
    public void GuardarAsignacion_UsuarioYaAsignado_LanzaArgumentException(int idRolNuevo)
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        Assert.ThrowsExactly<ArgumentException>(() => datos.GuardarAsignacion(
            new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = idRolNuevo }));
        Assert.AreEqual(1, datos.Asignaciones.Count);
    }

    [TestMethod]
    public void GuardarAsignacion_MismoUsuarioEnOtroProyecto_SePermite()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 2, IdUsuario = 1, IdRol = 2 });

        Assert.AreEqual(2, datos.Asignaciones.Count);
    }
}

// Ciclo 23
[TestClass]
public class DatosModificarAsignacionTests
{
    [TestMethod]
    public void ModificarAsignacion_Existente_CambiaElRol()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        AsignacionProyecto? resultado = datos.ModificarAsignacion(1, 1, 3);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(3, datos.LeerAsignacion(1, 1)!.IdRol);
        Assert.AreEqual(1, datos.Asignaciones.Count);
    }

    [TestMethod]
    [DataRow(1, 2)]
    [DataRow(999, 1)]
    [DataRow(1, 999)]
    public void ModificarAsignacion_Inexistente_DevuelveNull(int idProyecto, int idUsuario)
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        Assert.IsNull(datos.ModificarAsignacion(idProyecto, idUsuario, 3));
    }
}

// Ciclo 24
[TestClass]
public class DatosEliminarAsignacionTests
{
    [TestMethod]
    public void EliminarAsignacion_Existente_LaEliminaYConservaElUsuario()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        AsignacionProyecto? eliminada = datos.EliminarAsignacion(1, 1);

        Assert.IsNotNull(eliminada);
        Assert.IsNull(datos.LeerAsignacion(1, 1));
        Assert.IsNotNull(datos.LeerUsuario(1));
    }

    [TestMethod]
    [DataRow(1, 2)]
    [DataRow(999, 1)]
    [DataRow(1, 999)]
    public void EliminarAsignacion_Inexistente_DevuelveNull(int idProyecto, int idUsuario)
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });

        Assert.IsNull(datos.EliminarAsignacion(idProyecto, idUsuario));
        Assert.AreEqual(1, datos.Asignaciones.Count);
    }
}

// Ciclo 25
[TestClass]
public class DatosEliminarUsuarioAsignadoTests
{
    [TestMethod]
    public void EliminarUsuario_ConAsignaciones_EliminaSoloLasSuyas()
    {
        var datos = new Datos();
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = 2 });
        datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 2, IdRol = 2 });

        datos.EliminarUsuario(2);

        Assert.IsNull(datos.LeerAsignacion(1, 2));
        Assert.IsNotNull(datos.LeerAsignacion(1, 1));
    }
}

// Ciclo 26: DDT con lista de tuplas (dato de prueba, resultado esperado)
[TestClass]
public class DatosTieneAccesoTests
{
    public static IEnumerable<(string Escenario, bool Esperado)> CasosAcceso =>
        new List<(string, bool)>
        {
            ("correcto", true),
            ("caducidad futura", true),
            ("sin asignacion", false),
            ("cuenta inactiva", false),
            ("cuenta caducada", false),
            ("proyecto cancelado", false),
            ("proyecto finalizado", false),
            ("rol inactivo", false),
            ("rol inexistente", false)
        };

    [TestMethod]
    [DynamicData(nameof(CasosAcceso))]
    public void TieneAcceso_SegunElEscenario_DevuelveLoEsperado(string escenario, bool esperado)
    {
        var datos = new Datos();
        var rol = new Rol { Id = 2, Nombre = "Gestor" };
        datos.GuardarRol(rol);
        Usuario usuario = datos.LeerUsuario(1)!;
        Proyecto proyecto = datos.LeerProyecto(1)!;

        if (escenario != "sin asignacion")
        {
            int idRol = escenario == "rol inexistente" ? 99 : 2;
            datos.GuardarAsignacion(new AsignacionProyecto { IdProyecto = 1, IdUsuario = 1, IdRol = idRol });
        }

        switch (escenario)
        {
            case "caducidad futura": usuario.CaducidadCuenta = DateTime.Now.AddDays(1); break;
            case "cuenta inactiva": usuario.Activa = false; break;
            case "cuenta caducada": usuario.CaducidadCuenta = DateTime.Now.AddDays(-1); break;
            case "proyecto cancelado": proyecto.Cancelar(); break;
            case "proyecto finalizado": proyecto.Finalizar(); break;
            case "rol inactivo": rol.Desactivar(); break;
        }

        Assert.AreEqual(esperado, datos.TieneAcceso(1, 1));
    }
}