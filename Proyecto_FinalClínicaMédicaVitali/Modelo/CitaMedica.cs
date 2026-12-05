using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_FinalClínicaMédicaVitali.Modelo
{
    public class CitaMedica
    {
        public string IDCitaMedica { get; set; }
        public string IDPaciente { get; set; }

        public string Especialidad { get; set; }

        public string IDMedico { get; set; }

        public CitaMedica(string idMedico, string idPaciente, string idCitaMedica, string estado, DateOnly fecha, DateTime hora, string especialidad)
  
        {
            IDCitaMedica = idCitaMedica;
            IDPaciente = idPaciente;
            Especialidad = especialidad;
            IDMedico = idMedico;
        }
    }
}
