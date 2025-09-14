using PP130189Desafio2.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly string _connectionString;

        public CursoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Curso>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Curso";
                return await connection.QueryAsync<Curso>(sql);
            }
        }

        public async Task<Curso> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Curso WHERE IdCurso = @Id";
                return await connection.QuerySingleOrDefaultAsync<Curso>(sql, new { Id = id });
            }
        }

        public async Task<int> AddAsync(Curso curso)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Curso (Titulo, Descripcion, Nivel, IdInstructor) VALUES (@Titulo, @Descripcion, @Nivel, @IdInstructor); SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.QuerySingleAsync<int>(sql, curso);
            }
        }

        public async Task<bool> UpdateAsync(Curso curso)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Curso SET Titulo = @Titulo, Descripcion = @Descripcion, Nivel = @Nivel, IdInstructor = @IdInstructor WHERE IdCurso = @IdCurso";
                var affectedRows = await connection.ExecuteAsync(sql, curso);
                return affectedRows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Curso WHERE IdCurso = @Id";
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }
    }
}
