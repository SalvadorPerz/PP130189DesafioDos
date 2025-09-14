using PP130189Desafio2.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly string _connectionString;

        public InstructorRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Instructor>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Instructor";
                return await connection.QueryAsync<Instructor>(sql);
            }
        }

        public async Task<Instructor> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Instructor WHERE IdInstructor = @Id";
                return await connection.QuerySingleOrDefaultAsync<Instructor>(sql, new { Id = id });
            }
        }

        public async Task<int> AddAsync(Instructor instructor)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Instructor (Nombre, Especialidad, Email) VALUES (@Nombre, @Especialidad, @Email); SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.QuerySingleAsync<int>(sql, instructor);
            }
        }

        public async Task<bool> UpdateAsync(Instructor instructor)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Instructor SET Nombre = @Nombre, Especialidad = @Especialidad, Email = @Email WHERE IdInstructor = @IdInstructor";
                var affectedRows = await connection.ExecuteAsync(sql, instructor);
                return affectedRows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Instructor WHERE IdInstructor = @Id";
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }
    }
}
