using AutoMapper;
using PP130189Desafio2.DAL.Repositories;
using PP130189Desafio2.DTOs;
using PP130189Desafio2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public CursoService(ICursoRepository cursoRepository, IInstructorRepository instructorRepository, IMapper mapper)
        {
            _cursoRepository = cursoRepository;
            _instructorRepository = instructorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CursoDTO>> GetAllAsync()
        {
            var cursos = await _cursoRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CursoDTO>>(cursos);
        }

        public async Task<CursoDTO> GetByIdAsync(int id)
        {
            var curso = await _cursoRepository.GetByIdAsync(id);
            return _mapper.Map<CursoDTO>(curso);
        }

        public async Task<CursoDTO> AddAsync(CursoDTO cursoDto)
        {
            // Validation: Instructor must exist
            var instructor = await _instructorRepository.GetByIdAsync(cursoDto.IdInstructor);
            if (instructor == null)
            {
                throw new System.Exception("El instructor especificado no existe.");
            }

            // Validation: Nivel must be 'Básico', 'Intermedio', or 'Avanzado'
            var validLevels = new[] { "Básico", "Intermedio", "Avanzado" };
            if (!validLevels.Contains(cursoDto.Nivel))
            {
                throw new System.Exception("Nivel de curso no válido. Use 'Básico', 'Intermedio' o 'Avanzado'.");
            }

            var curso = _mapper.Map<Curso>(cursoDto);
            var newId = await _cursoRepository.AddAsync(curso);
            cursoDto.IdCurso = newId;
            return cursoDto;
        }

        public async Task<bool> UpdateAsync(CursoDTO cursoDto)
        {
            var curso = _mapper.Map<Curso>(cursoDto);
            return await _cursoRepository.UpdateAsync(curso);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _cursoRepository.DeleteAsync(id);
        }
    }
}