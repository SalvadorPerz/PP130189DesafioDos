using AutoMapper;
using PP130189Desafio2.DAL.Repositories;
using PP130189Desafio2.DTOs;
using PP130189Desafio2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public class InscripcionService : IInscripcionService
    {
        private readonly IInscripcionRepository _inscripcionRepository;
        private readonly IMapper _mapper;

        public InscripcionService(IInscripcionRepository inscripcionRepository, IMapper mapper)
        {
            _inscripcionRepository = inscripcionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InscripcionDTO>> GetAllAsync()
        {
            var inscripciones = await _inscripcionRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<InscripcionDTO>>(inscripciones);
        }

        public async Task<InscripcionDTO> GetByIdAsync(int id)
        {
            var inscripcion = await _inscripcionRepository.GetByIdAsync(id);
            return _mapper.Map<InscripcionDTO>(inscripcion);
        }

        public async Task<InscripcionDTO> AddAsync(InscripcionDTO inscripcionDto)
        {
            // Validation: Prevent duplicate inscriptions
            var existingInscriptions = await _inscripcionRepository.GetAllAsync();
            if (existingInscriptions.Any(i => i.IdEstudiante == inscripcionDto.IdEstudiante && i.IdCurso == inscripcionDto.IdCurso))
            {
                throw new System.Exception("El estudiante ya está inscrito en este curso.");
            }

            var inscripcion = _mapper.Map<Inscripcion>(inscripcionDto);
            var newId = await _inscripcionRepository.AddAsync(inscripcion);
            inscripcionDto.IdInscripcion = newId;
            return inscripcionDto;
        }

        public async Task<bool> UpdateAsync(InscripcionDTO inscripcionDto)
        {
            var inscripcion = _mapper.Map<Inscripcion>(inscripcionDto);
            return await _inscripcionRepository.UpdateAsync(inscripcion);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _inscripcionRepository.DeleteAsync(id);
        }
    }
}