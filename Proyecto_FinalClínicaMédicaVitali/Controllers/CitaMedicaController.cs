using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Proyecto_FinalClínicaMédicaVitali.Autenticación;
using Proyecto_FinalClínicaMédicaVitali.Datos;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Controllers
{
    [ApiController]
    [BasicAuthentication]
    [Route("api/[controller]")]
    public class CitaMedicaController : ControllerBase
    {
        private readonly ClinicaContext _db;
        private static readonly object Lock = new();

        public CitaMedicaController(ClinicaContext db)
        {
            _db = db;
        }

        [HttpGet]
        public ActionResult<IEnumerable<CitaMedica>> ObtenerTodas()
        {
            lock (Lock)
            {
                return Ok(_db.Citas.ToList());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<CitaMedica> ObtenerPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("El id de la cita médica es obligatorio.");
            }

            lock (Lock)
            {
                var cita = _db.Citas.Find(id);
                return cita is not null
                    ? Ok(cita)
                    : NotFound($"No se encontró la cita médica con id '{id}'.");
            }
        }

        [HttpPost]
        public ActionResult<CitaMedica> Crear([FromBody] CitaMedicaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var cita = new CitaMedica(
                request.IDMedico!,
                request.IDPaciente!,
                request.IDCitaMedica!,
                request.Estado!,
                request.Fecha!.Value,
                request.Hora!.Value,
                request.Especialidad!);

            lock (Lock)
            {
                if (_db.Citas.Find(cita.IDCitaMedica) is not null)
                {
                    return Conflict($"Ya existe una cita médica con id '{cita.IDCitaMedica}'.");
                }

                _db.Citas.Add(cita);
                _db.SaveChanges();
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = cita.IDCitaMedica }, cita);
        }

        [HttpPut("{id}")]
        public ActionResult<CitaMedica> Actualizar(string id, [FromBody] CitaMedicaUpdateRequest request)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("El id de la cita médica es obligatorio.");
            }

            lock (Lock)
            {
                var cita = _db.Citas.Find(id);
                if (cita is null)
                {
                    return NotFound($"No se encontró la cita médica con id '{id}'.");
                }

                if (request.IDPaciente is not null)
                {
                    cita.IDPaciente = request.IDPaciente;
                }

                if (request.Especialidad is not null)
                {
                    cita.Especialidad = request.Especialidad;
                }

                if (request.IDMedico is not null)
                {
                    cita.IDMedico = request.IDMedico;
                }

                if (request.Estado is not null)
                {
                    cita.Estado = request.Estado;
                }

                if (request.Fecha.HasValue)
                {
                    cita.Fecha = request.Fecha.Value;
                }

                if (request.Hora.HasValue)
                {
                    cita.Hora = request.Hora.Value;
                }

                _db.SaveChanges();
                return Ok(cita);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("El id de la cita médica es obligatorio.");
            }

            lock (Lock)
            {
                var cita = _db.Citas.Find(id);
                if (cita is null)
                {
                    return NotFound();
                }

                _db.Citas.Remove(cita);
                _db.SaveChanges();
                return NoContent();
            }
        }

        public sealed class CitaMedicaRequest
        {
            [Required]
            public string? IDCitaMedica { get; set; }

            [Required]
            public string? IDPaciente { get; set; }

            [Required]
            public string? Especialidad { get; set; }

            [Required]
            public string? IDMedico { get; set; }

            [Required]
            public string? Estado { get; set; }

            [Required]
            public DateOnly? Fecha { get; set; }

            [Required]
            public DateTime? Hora { get; set; }
        }

        public sealed class CitaMedicaUpdateRequest
        {
            public string? IDPaciente { get; set; }
            public string? Especialidad { get; set; }
            public string? IDMedico { get; set; }
            public string? Estado { get; set; }
            public DateOnly? Fecha { get; set; }
            public DateTime? Hora { get; set; }
        }
    }
}
