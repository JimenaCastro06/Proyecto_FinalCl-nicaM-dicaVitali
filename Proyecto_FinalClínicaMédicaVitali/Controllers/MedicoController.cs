using Microsoft.AspNetCore.Mvc;
using Proyecto_FinalClínicaMédicaVitali.Autenticación;
using Proyecto_FinalClínicaMédicaVitali.Datos;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Controllers
{
    [ApiController]
    [BasicAuthentication]
    [Route("api/[controller]")]
    public class MedicoController : ControllerBase
    {
        private readonly ClinicaContext _db;
        private static readonly object Lock = new();

        public MedicoController(ClinicaContext db)
        {
            _db = db;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Medico>> ObtenerTodos()
        {
            lock (Lock)
            {
                return Ok(_db.Medicos.ToList());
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
                var medico = _db.Medicos.Find(id);
                return medico is not null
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
                if (_db.Medicos.Find(medico.IDMedico) is not null)
                {
                    return Conflict($"Ya existe un médico con id '{medico.IDMedico}'.");
                }

                _db.Medicos.Add(medico);
                _db.SaveChanges();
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
                var medico = _db.Medicos.Find(id);
                if (medico is null)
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

                _db.SaveChanges();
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
                var medico = _db.Medicos.Find(id);
                if (medico is null)
                {
                    return NotFound();
                }

                _db.Medicos.Remove(medico);
                _db.SaveChanges();
                return NoContent();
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
