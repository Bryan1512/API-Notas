using Microsoft.AspNetCore.Mvc;
using API_de_Notas.Model;
using API_de_Notas.DTO;
namespace API_de_Notas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoteController : ControllerBase
    {
        //Metodo para obtener todo el
        [HttpGet ("ObtenerTodo")]
        public IActionResult GetAll()
        {
            var notas = Notas_Temporales.Notas.ToList();

            return Ok(notas);
        }


        [HttpGet("ObtenerPorId/{id}")]
        public IActionResult GetById(int id) {

            var nota = Notas_Temporales.Notas.FirstOrDefault(n => n.Id == id);

            if (nota == null)
                return NotFound();

            var NotaDTO = new NotaDTO
            {
                Id = nota.Id,
                Titulo = nota.Titulo,
                Contenido = nota.Contenido
            };

            return Ok(NotaDTO);
        }

        [HttpPost("Crear")]
        public IActionResult Crear([FromBody] CrearNotaDTO nuevaNota)
        {
            if (nuevaNota == null)
            {
                return BadRequest("El cuerpo de la solicitud no puede estar vacio");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nota = new Note
            {
                Id = Notas_Temporales.Notas.Count > 0
                ? Notas_Temporales.Notas.Max(n => n.Id) + 1
                : 1,

                Titulo = nuevaNota.Titulo,
                Contenido = nuevaNota.Contenido,
                FechaDeCreacion = DateTime.Now,
                FechaDeModificacion = DateTime.Now
            };

            var NotaDTO = new NotaDTO
            {
                Id = nota.Id,
                Titulo = nota.Titulo,
                Contenido = nota.Contenido,
            };

            Notas_Temporales.Notas.Add(nota);

            return CreatedAtAction(nameof(GetById), new { id = nota.Id }, NotaDTO);
        }

        [HttpPut("Actualizar/{id}")]
        public IActionResult Actualizar(int id, [FromBody] ActualizarDTO notaActualizada)
        {
            if (notaActualizada == null)
            {
                return BadRequest("El cuerpo de la solicitud no puede estar vacio");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var notaExistente = Notas_Temporales.Notas.FirstOrDefault(n => n.Id == id);
            if (notaExistente == null)
                return NotFound();

            notaExistente.Titulo = notaActualizada.Titulo;
            notaExistente.Contenido = notaActualizada.Contenido;
            notaExistente.FechaDeModificacion = DateTime.Now;

            var notaDTO = new NotaDTO
            {
                Id = notaExistente.Id,
                Titulo = notaExistente.Titulo,
                Contenido = notaExistente.Contenido,
            };


            return Ok(notaDTO);
        }

        [HttpDelete("Eliminar/{id}")]
        public IActionResult Eliminar(int id)
        {
            var notaExistente = Notas_Temporales.Notas.FirstOrDefault(n => n.Id == id);
            if (notaExistente == null)
                return NotFound();

            Notas_Temporales.Notas.Remove(notaExistente);
            return NoContent();
        }


    }
}
