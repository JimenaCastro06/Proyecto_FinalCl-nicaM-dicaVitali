#nullable enable
using System;
using System.Text.Json.Serialization;

namespace Proyecto_FinalClínicaMédicaVitali.Modelo
{
    public sealed class Paciente : Persona
    {
        [JsonPropertyName("id")]
        public string IDPaciente { get; }

        [JsonIgnore]
        public new int Estado => base.Estado;

        [JsonPropertyName("fecha_nacimiento")]
        public string FechaNacimiento { get; }

        [JsonPropertyName("genero")]
        public string Genero { get; }

        [JsonPropertyName("direccion")]
        public string Direccion { get; }

        [JsonPropertyName("telefono")]
        public string Telefono { get; }

        [JsonPropertyName("correo")]
        public string Correo { get; }

        [JsonPropertyName("estado_clinico")]
        public string EstadoClinico { get; }

        [JsonPropertyName("fecha_registro")]
        public DateTimeOffset FechaRegistro { get; }

        public Paciente(string idPaciente, string nombre, string cedula, string fechaNacimiento,
            string genero, string direccion, string telefono, string correo, string estadoClinico,
            DateTimeOffset fechaRegistro)
            : base(nombre, cedula, 0)
        {
            IDPaciente = idPaciente;
            FechaNacimiento = fechaNacimiento;
            Genero = genero;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
            EstadoClinico = estadoClinico;
            FechaRegistro = fechaRegistro;
        }
    }

    public sealed class DatosPaciente
    {
        [JsonPropertyName("nombre")] public string? Nombre { get; set; }
        [JsonPropertyName("cedula")] public string? Cedula { get; set; }
        [JsonPropertyName("fecha_nacimiento")] public string? FechaNacimiento { get; set; }
        [JsonPropertyName("genero")] public string? Genero { get; set; }
        [JsonPropertyName("direccion")] public string? Direccion { get; set; }
        [JsonPropertyName("telefono")] public string? Telefono { get; set; }
        [JsonPropertyName("correo")] public string? Correo { get; set; }
        [JsonPropertyName("estado_clinico")] public string? EstadoClinico { get; set; }
    }
}
