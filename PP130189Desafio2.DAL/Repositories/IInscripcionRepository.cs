using PP130189Desafio2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public interface IInscripcionRepository
    {
        Task<IEnumerable<Inscripcion>> GetAllAsync();
        Task<Inscripcion> GetByIdAsync(int id);
        Task<int> AddAsync(Inscripcion inscripcion);
        Task<bool> UpdateAsync(Inscripcion inscripcion);
        Task<bool> DeleteAsync(int id);
    }
}
