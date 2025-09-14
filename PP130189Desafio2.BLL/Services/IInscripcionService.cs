using PP130189Desafio2.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.BLL.Services
{
    public interface IInscripcionService
    {
        Task<IEnumerable<InscripcionDTO>> GetAllAsync();
        Task<InscripcionDTO> GetByIdAsync(int id);
        Task<InscripcionDTO> AddAsync(InscripcionDTO inscripcionDto);
        Task<bool> UpdateAsync(InscripcionDTO inscripcionDto);
        Task<bool> DeleteAsync(int id);
    }
}