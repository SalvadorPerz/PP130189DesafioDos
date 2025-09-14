using PP130189Desafio2.BLL.Services;
using PP130189Desafio2.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PP130189Desafio2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private readonly IEstudianteService _estudianteService;

        public EstudiantesController(IEstudianteService estudianteService)
        {
            _estudianteService = estudianteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var estudiantes = await _estudianteService.GetAllAsync();
            return Ok(estudiantes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var estudiante = await _estudianteService.GetByIdAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            return Ok(estudiante);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EstudianteDTO estudianteDto)
        {
            if (estudianteDto == null)
            {
                return BadRequest();
            }
            var createdEstudiante = await _estudianteService.AddAsync(estudianteDto);
            return CreatedAtAction(nameof(GetById), new { id = createdEstudiante.IdEstudiante }, createdEstudiante);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EstudianteDTO estudianteDto)
        {
            if (id != estudianteDto.IdEstudiante)
            {
                return BadRequest();
            }

            var result = await _estudianteService.UpdateAsync(estudianteDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _estudianteService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}