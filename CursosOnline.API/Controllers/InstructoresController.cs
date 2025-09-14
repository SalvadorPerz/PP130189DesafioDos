using PP130189Desafio2.BLL.Services;
using PP130189Desafio2.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PP130189Desafio2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructoresController : ControllerBase
    {
        private readonly IInstructorService _instructorService;

        public InstructoresController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var instructors = await _instructorService.GetAllAsync();
            return Ok(instructors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var instructor = await _instructorService.GetByIdAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return Ok(instructor);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstructorDTO instructorDto)
        {
            if (instructorDto == null)
            {
                return BadRequest();
            }
            var createdInstructor = await _instructorService.AddAsync(instructorDto);
            return CreatedAtAction(nameof(GetById), new { id = createdInstructor.IdInstructor }, createdInstructor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InstructorDTO instructorDto)
        {
            if (id != instructorDto.IdInstructor)
            {
                return BadRequest();
            }

            var result = await _instructorService.UpdateAsync(instructorDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _instructorService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}