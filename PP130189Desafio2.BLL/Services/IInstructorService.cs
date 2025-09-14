using PP130189Desafio2.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public interface IInstructorService
    {
        Task<IEnumerable<InstructorDTO>> GetAllAsync();
        Task<InstructorDTO> GetByIdAsync(int id);
        Task<InstructorDTO> AddAsync(InstructorDTO instructorDto);
        Task<bool> UpdateAsync(InstructorDTO instructorDto);
        Task<bool> DeleteAsync(int id);
    }
}