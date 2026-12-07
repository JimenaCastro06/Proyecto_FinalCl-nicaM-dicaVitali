#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Servicios
{
    public sealed class CedulaDuplicadaException : Exception
    {
        public CedulaDuplicadaException() : base("Ya existe un paciente con esa cédula.") { }
    }

    public sealed class ServicioPacientes
    {
        private readonly string archivo;
        private readonly object bloqueo = new();
        private readonly List<Paciente> pacientes;
        private readonly JsonSerializerOptions opciones =
            new(JsonSerializerDefaults.Web) { WriteIndented = true };

        public ServicioPacientes(IWebHostEnvironment entorno)
        {
            archivo = Path.Combine(entorno.ContentRootPath, "Datos", "pacientes.json");

            pacientes = File.Exists(archivo)
                ? JsonSerializer.Deserialize<List<Paciente>>(File.ReadAllText(archivo), opciones)
                    ?? throw new InvalidDataException("El archivo de pacientes debe contener una lista.")
                : new List<Paciente>();
        }

        public IReadOnlyList<Paciente> Listar()
        {
            lock (bloqueo) return pacientes.ToList();
        }

        public Paciente? Consultar(string id)
        {
            lock (bloqueo) return pacientes.Find(paciente => paciente.IDPaciente == id);
        }

        public Paciente? BuscarPorCedula(string cedula)
        {
            string clave = NormalizarCedula(cedula);
            lock (bloqueo) return pacientes.Find(paciente => paciente.Cedula == clave);
        }

        public Paciente Registrar(DatosPaciente datos)
        {
            lock (bloqueo)
            {
                var paciente = CrearPaciente(datos);
                Guardar(pacientes.Append(paciente));
                pacientes.Add(paciente);
                return paciente;
            }
        }

        public Paciente? Actualizar(string id, DatosPaciente datos)
        {
            lock (bloqueo)
            {
                int indice = pacientes.FindIndex(paciente => paciente.IDPaciente == id);
                if (indice == -1) return null;

                var actualizado = CrearPaciente(datos, pacientes[indice]);
                var cambios = pacientes.ToList();
                cambios[indice] = actualizado;
                Guardar(cambios);
                pacientes[indice] = actualizado;
                return actualizado;
            }
        }

        public bool Eliminar(string id)
        {
            lock (bloqueo)
            {
                int indice = pacientes.FindIndex(paciente => paciente.IDPaciente == id);
                if (indice == -1) return false;

                var cambios = pacientes.ToList();
                cambios.RemoveAt(indice);
                Guardar(cambios);
                pacientes.RemoveAt(indice);
                return true;
            }
        }

        private Paciente CrearPaciente(DatosPaciente datos, Paciente? anterior = null)
        {
            // Si un campo llega nulo al actualizar, usa el valor anterior.
            string nombre = Obligatorio(datos.Nombre ?? anterior?.Nombre, "nombre");
            string cedula = NormalizarCedula(datos.Cedula ?? anterior?.Cedula ?? "");
            string fecha = Obligatorio(datos.FechaNacimiento ?? anterior?.FechaNacimiento, "fecha_nacimiento");
            string genero = Obligatorio(datos.Genero ?? anterior?.Genero, "genero");
            string direccion = Obligatorio(datos.Direccion ?? anterior?.Direccion, "direccion");
            string telefono = Obligatorio(datos.Telefono ?? anterior?.Telefono, "telefono");
            string correo = Obligatorio(datos.Correo ?? anterior?.Correo, "correo");
            string estado = Obligatorio(datos.EstadoClinico ?? anterior?.EstadoClinico, "estado_clinico");

            if (pacientes.Any(paciente => paciente.Cedula == cedula &&
                paciente.IDPaciente != anterior?.IDPaciente))
                throw new CedulaDuplicadaException();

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

        private static string Obligatorio(string? valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"El campo {campo} es obligatorio.");

            return valor.Trim();
        }

        private static string NormalizarCedula(string valor)
        {
            string cedula = valor.Trim().Replace("-", "").Replace(" ", "");

            if (!Regex.IsMatch(cedula, @"\A[0-9]+\z"))
                throw new ArgumentException("La cédula debe contener dígitos.");

            return cedula;
        }

        private void Guardar(IEnumerable<Paciente> cambios)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(archivo)!);
            string temporal = archivo + ".tmp";

            try
            {
                File.WriteAllText(temporal, JsonSerializer.Serialize(cambios, opciones));
                File.Move(temporal, archivo, overwrite: true);
            }
            finally
            {
                File.Delete(temporal);
            }
        }
    }
}
