using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_FinalClínicaMédicaVitali.Modelo
{
    public class Medico : Persona
    {
        public string IDMedico { get; set; }
        public string Especialidad { get; set; }
        public int Telefono { get; set; }
        public string Correo { get; set; }
        public DateTime HorarioConsulta { get; set; }

        private Medico() { IDMedico = null!; Especialidad = null!; Correo = null!; }

        public Medico(string nombre, string cedula_profesional, int estado, int telefono,string correo, string idMedico,DateTime horario_consulta, string especialidad)
            : base(nombre, cedula_profesional, estado)
        {
            IDMedico = idMedico;
            Especialidad = especialidad;
            Telefono = telefono;
            Correo = correo;
            HorarioConsulta = horario_consulta;
        }
    }
}
