using PP130189Desafio2.BLL.Services;
using PP130189Desafio2.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PP130189Desafio2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly ICursoService _cursoService;

        public CursosController(ICursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cursos = await _cursoService.GetAllAsync();
            return Ok(cursos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var curso = await _cursoService.GetByIdAsync(id);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CursoDTO cursoDto)
        {
            if (cursoDto == null)
            {
                return BadRequest();
            }
            var createdCurso = await _cursoService.AddAsync(cursoDto);
            return CreatedAtAction(nameof(GetById), new { id = createdCurso.IdCurso }, createdCurso);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CursoDTO cursoDto)
        {
            if (id != cursoDto.IdCurso)
            {
                return BadRequest();
            }

            var result = await _cursoService.UpdateAsync(cursoDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cursoService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}