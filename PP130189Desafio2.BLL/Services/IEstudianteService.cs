using PP130189Desafio2.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public interface IEstudianteService
    {
        Task<IEnumerable<EstudianteDTO>> GetAllAsync();
        Task<EstudianteDTO> GetByIdAsync(int id);
        Task<EstudianteDTO> AddAsync(EstudianteDTO estudianteDto);
        Task<bool> UpdateAsync(EstudianteDTO estudianteDto);
        Task<bool> DeleteAsync(int id);
    }
}