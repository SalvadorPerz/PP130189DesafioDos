using AutoMapper;
using PP130189Desafio2.DAL.Repositories;
using PP130189Desafio2.DTOs;
using PP130189Desafio2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public InstructorService(IInstructorRepository instructorRepository, IMapper mapper)
        {
            _instructorRepository = instructorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InstructorDTO>> GetAllAsync()
        {
            var instructors = await _instructorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<InstructorDTO>>(instructors);
        }

        public async Task<InstructorDTO> GetByIdAsync(int id)
        {
            var instructor = await _instructorRepository.GetByIdAsync(id);
            return _mapper.Map<InstructorDTO>(instructor);
        }

        public async Task<InstructorDTO> AddAsync(InstructorDTO instructorDto)
        {
            var instructor = _mapper.Map<Instructor>(instructorDto);
            var newId = await _instructorRepository.AddAsync(instructor);
            instructorDto.IdInstructor = newId;
            return instructorDto;
        }

        public async Task<bool> UpdateAsync(InstructorDTO instructorDto)
        {
            var instructor = _mapper.Map<Instructor>(instructorDto);
            return await _instructorRepository.UpdateAsync(instructor);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _instructorRepository.DeleteAsync(id);
        }
    }
}