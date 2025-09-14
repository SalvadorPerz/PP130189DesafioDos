using PP130189Desafio2.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly string _connectionString;

        public EstudianteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Estudiante>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Estudiante";
                return await connection.QueryAsync<Estudiante>(sql);
            }
        }

        public async Task<Estudiante> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Estudiante WHERE IdEstudiante = @Id";
                return await connection.QuerySingleOrDefaultAsync<Estudiante>(sql, new { Id = id });
            }
        }

        public async Task<int> AddAsync(Estudiante estudiante)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Estudiante (Nombre, Email, FechaNacimiento) VALUES (@Nombre, @Email, @FechaNacimiento); SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.QuerySingleAsync<int>(sql, estudiante);
            }
        }

        public async Task<bool> UpdateAsync(Estudiante estudiante)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Estudiante SET Nombre = @Nombre, Email = @Email, FechaNacimiento = @FechaNacimiento WHERE IdEstudiante = @IdEstudiante";
                var affectedRows = await connection.ExecuteAsync(sql, estudiante);
                return affectedRows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Estudiante WHERE IdEstudiante = @Id";
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }
    }
}
