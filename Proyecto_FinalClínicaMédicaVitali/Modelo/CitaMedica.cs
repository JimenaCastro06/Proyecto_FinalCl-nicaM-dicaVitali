namespace Proyecto_FinalClínicaMédicaVitali.Modelo
{
    public class CitaMedica
    {
        public string IDCitaMedica { get; set; }
        public string IDPaciente { get; set; }

        public string Especialidad { get; set; }

        public string IDMedico { get; set; }

        public string Estado { get; set; }

        public DateOnly Fecha { get; set; }

        public DateTime Hora { get; set; }

        public CitaMedica(string idMedico, string idPaciente, string idCitaMedica, string estado, DateOnly fecha, DateTime hora, string especialidad)
  
        {
            IDCitaMedica = idCitaMedica;
            IDPaciente = idPaciente;
            Especialidad = especialidad;
            IDMedico = idMedico;
            Estado = estado;
            Fecha = fecha;
            Hora = hora;
        }
    }
}
