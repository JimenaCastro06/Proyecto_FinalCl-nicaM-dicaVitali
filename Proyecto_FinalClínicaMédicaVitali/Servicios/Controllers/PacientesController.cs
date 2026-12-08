using System;
using Proyecto_FinalClínicaMédicaVitali.Autenticación;
using Microsoft.AspNetCore.Mvc;
using Proyecto_FinalClínicaMédicaVitali.Modelo;
using Proyecto_FinalClínicaMédicaVitali.Servicios;

namespace Proyecto_FinalClínicaMédicaVitali.Controllers
{
    [ApiController]
    [Route("pacientes")]
    [BasicAuthentication]
    public class PacientesController : ControllerBase
    {
        private readonly ServicioPacientes servicio;

        public PacientesController(ServicioPacientes servicio)
        {
            this.servicio = servicio;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(servicio.Listar());
        }

        [HttpGet("{id}")]
        public IActionResult Consultar(string id)
        {
            var paciente = servicio.Consultar(id);

            if (paciente == null)
                return NotFound("Paciente no encontrado.");

            return Ok(paciente);
        }

        [HttpGet("cedula/{cedula}")]
        public IActionResult BuscarPorCedula(string cedula)
        {
            try
            {
                var paciente = servicio.BuscarPorCedula(cedula);

                if (paciente == null)
                    return NotFound("Paciente no encontrado.");

                return Ok(paciente);
            }
            catch (ArgumentException error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpPost]
        public IActionResult Registrar(DatosPaciente datos)
        {
            try
            {
                var paciente = servicio.Registrar(datos);
                return CreatedAtAction(nameof(Consultar), new { id = paciente.IDPaciente }, paciente);
            }
            catch (ArgumentException error)
            {
                return BadRequest(error.Message);
            }
            catch (CedulaDuplicadaException error)
            {
                return Conflict(error.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(string id, DatosPaciente datos)
        {
            try
            {
                var paciente = servicio.Actualizar(id, datos);

                if (paciente == null)
                    return NotFound("Paciente no encontrado.");

                return Ok(paciente);
            }
            catch (ArgumentException error)
            {
                return BadRequest(error.Message);
            }
            catch (CedulaDuplicadaException error)
            {
                return Conflict(error.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(string id)
        {
            if (!servicio.Eliminar(id))
                return NotFound("Paciente no encontrado.");

            return NoContent();
        }
    }
}
