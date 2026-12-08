#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Servicios
{
    public sealed class CedulaDuplicadaException : Exception
    {
        public CedulaDuplicadaException() : base("Ya existe un paciente con esa cédula.") { }
    }

    public sealed class ServicioPacientes
    {
        private readonly string cadenaConexion;
        private const string Columnas =
            "id, nombre, cedula, fecha_nacimiento, genero, direccion, telefono, correo, estado_clinico, fecha_registro";

        public ServicioPacientes(IConfiguration configuracion)
        {
            cadenaConexion = configuracion.GetConnectionString("Vitali")
                ?? throw new InvalidOperationException("Configurá ConnectionStrings:Vitali.");
        }

        public IReadOnlyList<Paciente> Listar()
        {
            using var conexion = AbrirConexion();
            using var comando = new MySqlCommand($"SELECT {Columnas} FROM pacientes ORDER BY id", conexion);
            using var lector = comando.ExecuteReader();
            var pacientes = new List<Paciente>();

            while (lector.Read())
                pacientes.Add(LeerPaciente(lector));

            return pacientes;
        }

        public Paciente? Consultar(string id)
        {
            using var conexion = AbrirConexion();
            return ConsultarUno(conexion, $"SELECT {Columnas} FROM pacientes WHERE id = @valor", id);
        }

        public Paciente? BuscarPorCedula(string cedula)
        {
            string clave = NormalizarCedula(cedula);
            using var conexion = AbrirConexion();
            return ConsultarUno(conexion, $"SELECT {Columnas} FROM pacientes WHERE cedula = @valor", clave);
        }

        public Paciente Registrar(DatosPaciente datos)
        {
            var paciente = CrearPaciente(datos);
            using var conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                $"INSERT INTO pacientes ({Columnas}) VALUES " +
                "(@id, @nombre, @cedula, @nacimiento, @genero, @direccion, @telefono, @correo, @estado, @registro)",
                conexion);
            AgregarParametros(comando, paciente);
            comando.Parameters.AddWithValue("@registro", paciente.FechaRegistro.ToString("O"));
            EjecutarEscritura(comando);
            return paciente;
        }

        public Paciente? Actualizar(string id, DatosPaciente datos)
        {
            using var conexion = AbrirConexion();
            using var transaccion = conexion.BeginTransaction();

            // Bloquea este registro hasta guardar, para conservar cambios simultáneos.
            var anterior = ConsultarUno(conexion,
                $"SELECT {Columnas} FROM pacientes WHERE id = @valor FOR UPDATE", id, transaccion);
            if (anterior is null)
                return null;

            var paciente = CrearPaciente(datos, anterior);
            using var comando = new MySqlCommand(
                "UPDATE pacientes SET nombre = @nombre, cedula = @cedula, fecha_nacimiento = @nacimiento, " +
                "genero = @genero, direccion = @direccion, telefono = @telefono, correo = @correo, " +
                "estado_clinico = @estado WHERE id = @id", conexion, transaccion);
            AgregarParametros(comando, paciente);
            EjecutarEscritura(comando);
            transaccion.Commit();
            return paciente;
        }

        public bool Eliminar(string id)
        {
            using var conexion = AbrirConexion();
            using var comando = new MySqlCommand("DELETE FROM pacientes WHERE id = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            return comando.ExecuteNonQuery() > 0;
        }

        private MySqlConnection AbrirConexion()
        {
            var conexion = new MySqlConnection(cadenaConexion);
            try
            {
                conexion.Open();
                return conexion;
            }
            catch
            {
                conexion.Dispose();
                throw;
            }
        }

        private static Paciente? ConsultarUno(MySqlConnection conexion, string sql, string valor,
            MySqlTransaction? transaccion = null)
        {
            using var comando = new MySqlCommand(sql, conexion, transaccion);
            comando.Parameters.AddWithValue("@valor", valor);
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerPaciente(lector) : null;
        }

        private static Paciente LeerPaciente(MySqlDataReader lector)
        {
            return new Paciente(
                lector.GetString(0), lector.GetString(1), lector.GetString(2),
                lector.GetString(3), lector.GetString(4), lector.GetString(5),
                lector.GetString(6), lector.GetString(7), lector.GetString(8),
                DateTimeOffset.ParseExact(lector.GetString(9), "O", CultureInfo.InvariantCulture));
        }

        private static void AgregarParametros(MySqlCommand comando, Paciente paciente)
        {
            comando.Parameters.AddWithValue("@id", paciente.IDPaciente);
            comando.Parameters.AddWithValue("@nombre", paciente.Nombre);
            comando.Parameters.AddWithValue("@cedula", paciente.Cedula);
            comando.Parameters.AddWithValue("@nacimiento", paciente.FechaNacimiento);
            comando.Parameters.AddWithValue("@genero", paciente.Genero);
            comando.Parameters.AddWithValue("@direccion", paciente.Direccion);
            comando.Parameters.AddWithValue("@telefono", paciente.Telefono);
            comando.Parameters.AddWithValue("@correo", paciente.Correo);
            comando.Parameters.AddWithValue("@estado", paciente.EstadoClinico);
        }

        private static void EjecutarEscritura(MySqlCommand comando)
        {
            try
            {
                comando.ExecuteNonQuery();
            }
            catch (MySqlException error) when (error.Number == 1062)
            {
                throw new CedulaDuplicadaException();
            }
        }

        private static string Obligatorio(string? valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"El campo {campo} es obligatorio.");
            return valor.Trim();
        }

        private static Paciente CrearPaciente(DatosPaciente datos, Paciente? anterior = null)
        {
            string nombre = Obligatorio(datos.Nombre ?? anterior?.Nombre, "nombre");
            string cedula = NormalizarCedula(datos.Cedula ?? anterior?.Cedula ?? "");
            string fecha = Obligatorio(datos.FechaNacimiento ?? anterior?.FechaNacimiento, "fecha_nacimiento");
            string genero = Obligatorio(datos.Genero ?? anterior?.Genero, "genero");
            string direccion = Obligatorio(datos.Direccion ?? anterior?.Direccion, "direccion");
            string telefono = Obligatorio(datos.Telefono ?? anterior?.Telefono, "telefono");
            string correo = Obligatorio(datos.Correo ?? anterior?.Correo, "correo");
            string estado = Obligatorio(datos.EstadoClinico ?? anterior?.EstadoClinico, "estado_clinico");

            if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var nacimiento) ||
                nacimiento > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Ingresá una fecha de nacimiento válida en formato AAAA-MM-DD.");

            if (genero != "Masculino" && genero != "Femenino" && genero != "Otro")
                throw new ArgumentException("El género debe ser Masculino, Femenino u Otro.");

            int digitos = telefono.Count(caracter => caracter >= '0' && caracter <= '9');
            if (!Regex.IsMatch(telefono, @"\A\+?[0-9() -]+\z") || digitos < 8 || digitos > 15)
                throw new ArgumentException("El teléfono debe contener entre 8 y 15 dígitos.");

            if (!MailAddress.TryCreate(correo, out var direccionCorreo) ||
                direccionCorreo.Address != correo || !direccionCorreo.Host.Contains('.'))
                throw new ArgumentException("El correo electrónico es inválido.");

            return new Paciente(
                anterior?.IDPaciente ?? Guid.NewGuid().ToString(),
                nombre, cedula, fecha, genero, direccion, telefono, correo, estado,
                anterior?.FechaRegistro ?? DateTimeOffset.UtcNow);
        }

        private static string NormalizarCedula(string valor)
        {
            string cedula = valor.Trim().Replace("-", "").Replace(" ", "");
            if (cedula.Length > 255 || !Regex.IsMatch(cedula, @"\A[0-9]+\z"))
                throw new ArgumentException("La cédula debe contener entre 1 y 255 dígitos.");

            return cedula;
        }
    }
}
