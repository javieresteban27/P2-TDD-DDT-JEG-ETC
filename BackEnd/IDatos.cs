using Nucleo.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BackEnd
{
    public interface IDatos
    {
        public Dictionary<int, Usuario> Usuarios { get; }
        public Dictionary<int, Rol> Roles { get; }
        public Dictionary<int, Proyecto> Proyectos { get; }
        public List<EntradaLog> Logs { get; }

        #region Usuarios
        Usuario? GuardarUsuario(Usuario usuario);
        Usuario? LeerUsuario(int idUsuario);
        Usuario? LeerUsuario(string eMail);
        IEnumerable<Usuario> LeerUsuarios(string? nombre = null, bool? activo = null);
        Usuario? EliminarUsuario(int idUsuario);
        Usuario? ModificarUsuario(int idUsuario, Usuario cambios);

        Usuario? LeerUsuarioPorLogin(string? login);

        #endregion

        #region Roles
        Rol? GuardarRol(Rol rol);
        Rol? LeerRol(int idRol);
        Rol? EliminarRol(int idRol);
        #endregion

        #region Proyectos
        Proyecto? GuardarProyecto(Proyecto proyecto);
        Proyecto? LeerProyecto(int idProyecto);
        Proyecto? EliminarProyecto(int idProyecto);

        IEnumerable<Proyecto> LeerProyectos();
        #endregion

        #region Log
        void AgregarLog(EntradaLog log);
        int LimpiarLog();
        #endregion

        #region Asignaciones
        public List<AsignacionProyecto> Asignaciones { get; }
        AsignacionProyecto? GuardarAsignacion(AsignacionProyecto asignacion);
        IEnumerable<Usuario> LeerUsuariosDeProyecto(int idProyecto);
        AsignacionProyecto? LeerAsignacion(int idProyecto, int idUsuario);
        AsignacionProyecto? ModificarAsignacion(int idProyecto, int idUsuario, int idRol);
        AsignacionProyecto? EliminarAsignacion(int idProyecto, int idUsuario);
        bool TieneAcceso(int idProyecto, int idUsuario);

        #endregion

        void Reiniciar();
    }
}
