using Nucleo.Modelos;
using Nucleo.Seguridad;

namespace BackEnd
{
    public class Datos : IDatos
    {
        public Dictionary<int, Usuario> Usuarios { get; }
            = new Dictionary<int, Usuario>();

        public Dictionary<int, Rol> Roles { get; }
            = new Dictionary<int, Rol>();

        public Dictionary<int, Proyecto> Proyectos { get; }
            = new Dictionary<int, Proyecto>();

        public List<EntradaLog> Logs { get; }
            = new List<EntradaLog>();

        private int SiguienteIdUsuario = 1;
        private int SiguienteIdRol = 1;
        private int SiguienteIdProyecto = 1;

        public Datos()
        {
            var administrador = CrearUsuarioInicial(1, "uadmin", "Administrador", "Sistema General", "uadmin@ubu.es");
            var tester = CrearUsuarioInicial(2, "utester", "Tester", "De Pruebas", "utester@ubu.es");

            Usuarios.Add(administrador.IdUsuario, administrador);
            Usuarios.Add(tester.IdUsuario, tester);

            SiguienteIdUsuario = 3;

            var proyectoPrueba = new Proyecto
            { 
                Id = 1,
                Nombre = "Proyecto test",
                Descripcion = "Este es un proyecto almacenado en la base de datos.",
                Siglas = "PT",
            };

            Proyectos.Add(proyectoPrueba.Id, proyectoPrueba);
        }

        private static Usuario CrearUsuarioInicial(int id, string login, string nombre, string apellidos, string mail)
        {
            return new Usuario
            {
                IdUsuario = id,
                Nombre_usuario = login,
                Nombre = nombre,
                Apellidos = apellidos,
                Mail = mail,
                Password = ServicioHash.Generar("Clave123!"),
                TieneCredencialesConfiguradas = true
            };
        }

        #region USUARIOS

        public Usuario? GuardarUsuario(Usuario usuario)
        {
            ArgumentNullException.ThrowIfNull(usuario);

            ComprobarCorreoNoDuplicado(usuario.Mail, usuario.IdUsuario);
            if (usuario.IdUsuario <= 0)
            {
                while (Usuarios.ContainsKey(SiguienteIdUsuario))
                {
                    SiguienteIdUsuario++;
                }

                usuario.IdUsuario = SiguienteIdUsuario++;
                Usuarios.Add(usuario.IdUsuario, usuario);

                AgregarLog(
                    new EntradaLog(
                        $"Usuario añadido: {usuario.Mail}"));
            }
            else
            {
                Usuarios[usuario.IdUsuario] = usuario;

                SiguienteIdUsuario = Math.Max(
                    SiguienteIdUsuario,
                    usuario.IdUsuario + 1);

                AgregarLog(
                    new EntradaLog(
                        $"Usuario actualizado: {usuario.Mail}"));
            }

            return usuario;
        }

        private void ComprobarCorreoNoDuplicado(string mail, int idUsuario)
        {
            bool duplicado = Usuarios.Values.Any(u =>
                u.IdUsuario != idUsuario &&
                string.Equals(u.Mail, mail, StringComparison.OrdinalIgnoreCase));

            if (duplicado)
            {
                throw new ArgumentException(
                    "Ya existe un usuario con ese correo.",
                    nameof(mail));
            }
        }

        public Usuario? EliminarUsuario(int idUsuario)
        {
            if (!Usuarios.Remove(
                idUsuario,
                out Usuario? usuario))
            {
                return null;
            }

            Asignaciones.RemoveAll(a => a.IdUsuario == idUsuario);

            AgregarLog(
                new EntradaLog(
                    $"Usuario eliminado: {usuario.Mail}"));

            return usuario;
        }

        public Usuario? LeerUsuario(int idUsuario)
        {
            return Usuarios.TryGetValue(
                idUsuario,
                out Usuario? usuario)
                    ? usuario
                    : null;
        }

        public Usuario? LeerUsuario(string eMail)
        {
            foreach (Usuario usuario in Usuarios.Values)
            {
                if (string.Equals(
                    usuario.Mail,
                    eMail,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return usuario;
                }
            }

            return null;
        }

        public IEnumerable<Usuario> LeerUsuarios(string? nombre = null, bool? activo = null)
        {
            return Usuarios.Values
                .Where(u => CoincideNombre(u, nombre) && CoincideActivo(u, activo))
                .ToList();
        }

        private static bool CoincideNombre(Usuario usuario, string? nombre)
        {
            return string.IsNullOrWhiteSpace(nombre)
                || usuario.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase);
        }

        private static bool CoincideActivo(Usuario usuario, bool? activo)
        {
            return !activo.HasValue || usuario.Activa == activo.Value;
        }

        public Usuario? ModificarUsuario(int idUsuario, Usuario cambios)
        {
            Usuario? existente = LeerUsuario(idUsuario);

            if (existente is null)
            {
                return null;
            }

            ComprobarCorreoNoDuplicado(cambios.Mail, idUsuario);

            existente.Nombre_usuario = cambios.Nombre_usuario;
            existente.Nombre = cambios.Nombre;
            existente.Apellidos = cambios.Apellidos;
            existente.Mail = cambios.Mail;

            AgregarLog(new EntradaLog($"Usuario actualizado: {existente.Mail}"));

            return existente;
        }

        public Usuario? LeerUsuarioPorLogin(string? login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                return null;
            }

            return Usuarios.Values.FirstOrDefault(u =>
                string.Equals(u.Nombre_usuario, login, StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region LOGS

        public void AgregarLog(EntradaLog log)
        {
            Logs.Add(log);
        }

        public int LimpiarLog()
        {
            int cantidadEliminada = Logs.Count;

            Logs.Clear();

            return cantidadEliminada;
        }

        #endregion

        #region PROYECTOS

        public Proyecto? GuardarProyecto(Proyecto proyecto)
        {
            if (proyecto.Id <= 0)
            {
                while (Proyectos.ContainsKey(
                    SiguienteIdProyecto))
                {
                    SiguienteIdProyecto++;
                }

                proyecto.Id = SiguienteIdProyecto++;

                Proyectos.Add(
                    proyecto.Id,
                    proyecto);

                AgregarLog(
                    new EntradaLog(
                        $"Proyecto añadido: {proyecto.Nombre}"));
            }
            else
            {
                Proyectos[proyecto.Id] = proyecto;

                SiguienteIdProyecto = Math.Max(
                    SiguienteIdProyecto,
                    proyecto.Id + 1);

                AgregarLog(
                    new EntradaLog(
                        $"Proyecto actualizado: {proyecto.Nombre}"));
            }

            return proyecto;
        }

        public Proyecto? LeerProyecto(int idProyecto)
        {
            return Proyectos.TryGetValue(
                idProyecto,
                out Proyecto? proyecto)
                    ? proyecto
                    : null;
        }

        public IEnumerable<Proyecto> LeerProyectos()
        {
            return Proyectos.Values.ToList();
        }

        public Proyecto? EliminarProyecto(int idProyecto)
        {
            if (!Proyectos.Remove(
                idProyecto,
                out Proyecto? proyecto))
            {
                return null;
            }

            AgregarLog(
                new EntradaLog(
                    $"Proyecto eliminado: {proyecto.Nombre}"));

            return proyecto;
        }

        #endregion

        #region ROLES

        public Rol? GuardarRol(Rol rol)
        {
            if (rol.Id <= 0)
            {
                while (Roles.ContainsKey(
                    SiguienteIdRol))
                {
                    SiguienteIdRol++;
                }

                rol.Id = SiguienteIdRol++;

                Roles.Add(
                    rol.Id,
                    rol);

                AgregarLog(
                    new EntradaLog(
                        $"Rol añadido: {rol.Nombre}"));
            }
            else
            {
                Roles[rol.Id] = rol;

                SiguienteIdRol = Math.Max(
                    SiguienteIdRol,
                    rol.Id + 1);

                AgregarLog(
                    new EntradaLog(
                        $"Rol actualizado: {rol.Nombre}"));
            }

            return rol;
        }

        public Rol? LeerRol(int idRol)
        {
            return Roles.TryGetValue(
                idRol,
                out Rol? rol)
                    ? rol
                    : null;
        }

        public Rol? EliminarRol(int idRol)
        {
            if (!Roles.Remove(
                idRol,
                out Rol? rol))
            {
                return null;
            }

            AgregarLog(
                new EntradaLog(
                    $"Rol eliminado: {rol.Nombre}"));

            return rol;
        }

        #endregion


        #region ASIGNACIONES

        public List<AsignacionProyecto> Asignaciones { get; }
            = new List<AsignacionProyecto>();

        public AsignacionProyecto? GuardarAsignacion(AsignacionProyecto asignacion)
        {
            if (LeerAsignacion(asignacion.IdProyecto, asignacion.IdUsuario) != null)
            {
                throw new ArgumentException(
                    "El usuario ya tiene un rol en este proyecto.",
                    nameof(asignacion));
            }

            Asignaciones.Add(asignacion);

            return asignacion;
        }

        public IEnumerable<Usuario> LeerUsuariosDeProyecto(int idProyecto)
        {
            return Asignaciones
                .Where(a => a.IdProyecto == idProyecto)
                .Select(a => LeerUsuario(a.IdUsuario))
                .OfType<Usuario>()
                .ToList();
        }

        public AsignacionProyecto? LeerAsignacion(int idProyecto, int idUsuario)
        {
            return Asignaciones.FirstOrDefault(
                a => a.IdProyecto == idProyecto && a.IdUsuario == idUsuario);
        }

        public AsignacionProyecto? ModificarAsignacion(int idProyecto, int idUsuario, int idRol)
        {
            AsignacionProyecto? asignacion = LeerAsignacion(idProyecto, idUsuario);

            if (asignacion is null)
            {
                return null;
            }

            asignacion.IdRol = idRol;

            return asignacion;
        }

        public AsignacionProyecto? EliminarAsignacion(int idProyecto, int idUsuario)
        {
            AsignacionProyecto? asignacion = LeerAsignacion(idProyecto, idUsuario);

            if (asignacion is null)
            {
                return null;
            }

            Asignaciones.Remove(asignacion);

            return asignacion;
        }

        public bool TieneAcceso(int idProyecto, int idUsuario)
        {
            AsignacionProyecto? asignacion = LeerAsignacion(idProyecto, idUsuario);

            if (asignacion is null)
            {
                return false;
            }

            Usuario? usuario = LeerUsuario(idUsuario);
            Proyecto? proyecto = LeerProyecto(idProyecto);
            Rol? rol = LeerRol(asignacion.IdRol);

            return usuario is { Activa: true }
                && !CuentaCaducada(usuario)
                && proyecto is { Activo: true }
                && rol is { Activo: true };
        }

        private static bool CuentaCaducada(Usuario usuario)
        {
            // DateTime.MinValue significa que la cuenta no caduca
            return usuario.CaducidadCuenta != DateTime.MinValue
                && usuario.CaducidadCuenta <= DateTime.Now;
        }

        #endregion

        public void Reiniciar()
        {
            Usuarios.Clear();
            Roles.Clear();
            Proyectos.Clear();
            Logs.Clear();
            Asignaciones.Clear();

            SiguienteIdUsuario = 1;
            SiguienteIdRol = 1;
            SiguienteIdProyecto = 1;
        }
    }
}