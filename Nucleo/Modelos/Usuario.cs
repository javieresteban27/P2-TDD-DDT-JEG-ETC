using Nucleo.Seguridad;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Nucleo.Modelos
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public required string Nombre_usuario { get; set; }
        public required string Nombre { get; set; }
        public required string Apellidos { get; set; }
        public required string Mail { get; set; }
        public Usuario() { }

        [SetsRequiredMembers]
        public Usuario(string eMail, string nombre, string apellidos, string password)
        {
            Nombre_usuario = eMail;
            Nombre = nombre;
            Apellidos = apellidos;
            Mail = eMail;
            CambiaPassword(password);
        }

        [JsonIgnore]
        public string EMail
        {
            get => Mail;
            set => Mail = value;
        }

        public bool EsAdministrador { get; set; }
        public bool EsGestor { get; set; }
        public bool EsUsuario { get; set; } = true;

        // Se almacena el resultado del hash, no la contraseña en texto plano.
        public ResultadoHash Password { get; set; } = new();

        public bool TieneCredencialesConfiguradas { get; set; }
        public bool Activa { get; set; } = true;
        public int IntentosErroneos { get; set; }
        public int ListaPasswordsCount => _listaPasswords.Count;

        // DateTime.MinValue representa una fecha aún no registrada.
        public DateTime FechaUltimoAcceso { get; set; } = DateTime.MinValue;
        public DateTime FechaAccesoActual { get; set; } = DateTime.MinValue;
        public DateTime UltimoCambioPassword { get; set; } = DateTime.MinValue;
        public DateTime BloquearAccesoHasta { get; set; } = DateTime.MinValue;
        public DateTime CaducidadCuenta { get; set; } = DateTime.MinValue;

        private readonly List<ResultadoHash> _listaPasswords = new();

        public bool EstaBloqueado()
        {
            if (BloquearAccesoHasta == DateTime.MinValue)
            {
                return false;
            }

            if (DateTime.Now < BloquearAccesoHasta)
            {
                return true;
            }

            BloquearAccesoHasta = DateTime.MinValue;
            IntentosErroneos = 0;

            return false;
        }

        public void RegistrarFallo()
        {
            if (EstaBloqueado())
            {
                return;
            }

            IntentosErroneos++;

            if (IntentosErroneos >= 3)
            {
                BloquearAccesoHasta = DateTime.Now.AddMinutes(1);
            }
        }

        public void RegistrarExito()
        {
            IntentosErroneos = 0;
            BloquearAccesoHasta = DateTime.MinValue;
        }

        public bool CompruebaPassword(string password)
        {
            if (EstaBloqueado() || !TieneCredencialesConfiguradas)
            {
                return false;
            }

            if (!ServicioHash.Verificar(password, Password))
            {
                RegistrarFallo();
                return false;
            }

            RegistrarExito();
            FechaUltimoAcceso = FechaAccesoActual;
            FechaAccesoActual = DateTime.Now;

            return true;
        }

        public bool CambiaPassword(string nueva)
        {
            if (TieneCredencialesConfiguradas ||
                !ServicioContrasenas.EsValida(nueva))
            {
                return false;
            }

            Password = ServicioHash.Generar(nueva);
            UltimoCambioPassword = DateTime.Now;
            TieneCredencialesConfiguradas = true;

            if (_listaPasswords.Count > 10)
            {
                _listaPasswords.RemoveAt(0);
            }

            _listaPasswords.Add(Password);
            return true;
        }

        public bool CambiaPassword(string anterior, string nueva)
        {
            if (!ServicioContrasenas.EsValida(nueva) ||
                anterior == nueva ||
                !CompruebaPassword(anterior))
            {
                return false;
            }

            bool puedeCambiar = true;

            foreach (ResultadoHash passwordAnterior in _listaPasswords)
            {
                puedeCambiar &= !ServicioHash.Verificar(nueva, passwordAnterior);
            }

            if (!puedeCambiar)
            {
                return false;
            }

            ResultadoHash passwordActual = Password;
            Password = ServicioHash.Generar(nueva);
            UltimoCambioPassword = DateTime.Now;

            if (_listaPasswords.Count > 10)
            {
                _listaPasswords.RemoveAt(0);
            }

            _listaPasswords.Add(passwordActual);
            return true;
        }

        public override string ToString()
        {
            return $"Usuario {{ IdUsuario: {IdUsuario}, Nombre_usuario: {Nombre_usuario}, Mail: {Mail} }}";
        }
    }
}