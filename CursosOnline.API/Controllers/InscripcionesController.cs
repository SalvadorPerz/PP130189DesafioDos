using PP130189Desafio2.BLL.Services;
using PP130189Desafio2.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PP130189Desafio2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscripcionesController : ControllerBase
    {
        private readonly IInscripcionService _inscripcionService;

        public InscripcionesController(IInscripcionService inscripcionService)
        {
            _inscripcionService = inscripcionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inscripciones = await _inscripcionService.GetAllAsync();
            return Ok(inscripciones);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var inscripcion = await _inscripcionService.GetByIdAsync(id);
            if (inscripcion == null)
            {
                return NotFound();
            }
            return Ok(inscripcion);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InscripcionDTO inscripcionDto)
        {
            if (inscripcionDto == null)
            {
                return BadRequest();
            }
            var createdInscripcion = await _inscripcionService.AddAsync(inscripcionDto);
            return CreatedAtAction(nameof(GetById), new { id = createdInscripcion.IdInscripcion }, createdInscripcion);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InscripcionDTO inscripcionDto)
        {
            if (id != inscripcionDto.IdInscripcion)
            {
                return BadRequest();
            }

            var result = await _inscripcionService.UpdateAsync(inscripcionDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _inscripcionService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}