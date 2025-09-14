using AutoMapper;
using PP130189Desafio2.DAL.Repositories;
using PP130189Desafio2.DTOs;
using PP130189Desafio2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly IMapper _mapper;

        public EstudianteService(IEstudianteRepository estudianteRepository, IMapper mapper)
        {
            _estudianteRepository = estudianteRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EstudianteDTO>> GetAllAsync()
        {
            var estudiantes = await _estudianteRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<EstudianteDTO>>(estudiantes);
        }

        public async Task<EstudianteDTO> GetByIdAsync(int id)
        {
            var estudiante = await _estudianteRepository.GetByIdAsync(id);
            return _mapper.Map<EstudianteDTO>(estudiante);
        }

        public async Task<EstudianteDTO> AddAsync(EstudianteDTO estudianteDto)
        {
            var estudiante = _mapper.Map<Estudiante>(estudianteDto);
            var newId = await _estudianteRepository.AddAsync(estudiante);
            estudianteDto.IdEstudiante = newId;
            return estudianteDto;
        }

        public async Task<bool> UpdateAsync(EstudianteDTO estudianteDto)
        {
            var estudiante = _mapper.Map<Estudiante>(estudianteDto);
            return await _estudianteRepository.UpdateAsync(estudiante);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _estudianteRepository.DeleteAsync(id);
        }
    }
}