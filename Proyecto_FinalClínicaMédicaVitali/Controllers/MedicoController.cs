using Microsoft.AspNetCore.Mvc;
using Proyecto_FinalClínicaMédicaVitali.Autenticación;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Controllers
{
    [ApiController]
    [BasicAuthentication]
    [Route("api/[controller]")]
    public class MedicoController : ControllerBase
    {
        private static readonly Dictionary<string, Medico> Medicos = new();
        private static readonly object Lock = new();

        [HttpGet]
        public ActionResult<IEnumerable<Medico>> ObtenerTodos()
        {
            lock (Lock)
            {
                return Ok(Medicos.Values.ToList());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Medico> ObtenerPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("El id del médico es obligatorio.");
            }

            lock (Lock)
            {
                return Medicos.TryGetValue(id, out var medico)
                    ? Ok(medico)
                    : NotFound($"No se encontró el médico con id '{id}'.");
            }
        }

        [HttpPost]
        public ActionResult<Medico> Crear([FromBody] MedicoRequest request)
        {
            if (request is null || !request.EsValida())
            {
                return BadRequest("Todos los datos del médico son obligatorios y no pueden ser nulos o vacíos.");
            }

            var medico = new Medico(
                request.Nombre!,
                request.Cedula!,
                request.Estado!.Value,
                request.Telefono!.Value,
                request.Correo!,
                request.IDMedico!,
                request.HorarioConsulta!.Value,
                request.Especialidad!);

            lock (Lock)
            {
                if (Medicos.ContainsKey(medico.IDMedico))
                {
                    return Conflict($"Ya existe un médico con id '{medico.IDMedico}'.");
                }

                Medicos.Add(medico.IDMedico, medico);
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = medico.IDMedico }, medico);
        }

        [HttpPut("{id}")]
        public ActionResult<Medico> Actualizar(string id, [FromBody] MedicoUpdateRequest request)
        {
            if (string.IsNullOrWhiteSpace(id) || request is null)
            {
                return BadRequest("El id y los datos de actualización son obligatorios.");
            }

            if (!request.TieneDatos())
            {
                return BadRequest("Debe indicar al menos un dato no nulo para actualizar.");
            }

            lock (Lock)
            {
                if (!Medicos.TryGetValue(id, out var medico))
                {
                    return NotFound($"No se encontró el médico con id '{id}'.");
                }

                if (request.Nombre is not null)
                {
                    medico.Nombre = request.Nombre;
                }

                if (request.Cedula is not null)
                {
                    medico.Cedula = request.Cedula;
                }

                if (request.Estado.HasValue)
                {
                    medico.Estado = request.Estado.Value;
                }

                if (request.Telefono.HasValue)
                {
                    medico.Telefono = request.Telefono.Value;
                }

                if (request.Correo is not null)
                {
                    medico.Correo = request.Correo;
                }

                if (request.HorarioConsulta.HasValue)
                {
                    medico.HorarioConsulta = request.HorarioConsulta.Value;
                }

                if (request.Especialidad is not null)
                {
                    medico.Especialidad = request.Especialidad;
                }

                return Ok(medico);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("El id del médico es obligatorio.");
            }

            lock (Lock)
            {
                return Medicos.Remove(id) ? NoContent() : NotFound();
            }
        }

        public sealed class MedicoRequest
        {
            public string? Nombre { get; set; }
            public string? Cedula { get; set; }
            public int? Estado { get; set; }
            public int? Telefono { get; set; }
            public string? Correo { get; set; }
            public string? IDMedico { get; set; }
            public DateTime? HorarioConsulta { get; set; }
            public string? Especialidad { get; set; }

            public bool EsValida() =>
                !string.IsNullOrWhiteSpace(Nombre) &&
                !string.IsNullOrWhiteSpace(Cedula) &&
                Estado.HasValue &&
                Telefono.HasValue &&
                !string.IsNullOrWhiteSpace(Correo) &&
                !string.IsNullOrWhiteSpace(IDMedico) &&
                HorarioConsulta.HasValue &&
                !string.IsNullOrWhiteSpace(Especialidad);
        }

        public sealed class MedicoUpdateRequest
        {
            public string? Nombre { get; set; }
            public string? Cedula { get; set; }
            public int? Estado { get; set; }
            public int? Telefono { get; set; }
            public string? Correo { get; set; }
            public DateTime? HorarioConsulta { get; set; }
            public string? Especialidad { get; set; }

            public bool TieneDatos() =>
                Nombre is not null ||
                Cedula is not null ||
                Estado.HasValue ||
                Telefono.HasValue ||
                Correo is not null ||
                HorarioConsulta.HasValue ||
                Especialidad is not null;
        }
    }
}
