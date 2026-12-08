using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_FinalClínicaMédicaVitali.Modelo
{
    public class Persona
    {
            public string Nombre { get; set; }
            public string Cedula { get; set; }

            public int Estado { get; set; }
            protected Persona() { Nombre = null!; Cedula = null!; }

            public Persona(string nombre, string cedula, int estado)
            {
                Nombre = nombre;
                Cedula = cedula;
                Estado = estado;
            }
    }
}
