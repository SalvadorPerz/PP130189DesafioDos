using PP130189Desafio2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public interface IInstructorRepository
    {
        Task<IEnumerable<Instructor>> GetAllAsync();
        Task<Instructor> GetByIdAsync(int id);
        Task<int> AddAsync(Instructor instructor);
        Task<bool> UpdateAsync(Instructor instructor);
        Task<bool> DeleteAsync(int id);
    }
}
