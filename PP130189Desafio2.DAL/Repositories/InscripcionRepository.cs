using PP130189Desafio2.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP130189Desafio2.DAL.Repositories
{
    public class InscripcionRepository : IInscripcionRepository
    {
        private readonly string _connectionString;

        public InscripcionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Inscripcion>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Inscripcion";
                return await connection.QueryAsync<Inscripcion>(sql);
            }
        }

        public async Task<Inscripcion> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Inscripcion WHERE IdInscripcion = @Id";
                return await connection.QuerySingleOrDefaultAsync<Inscripcion>(sql, new { Id = id });
            }
        }

        public async Task<int> AddAsync(Inscripcion inscripcion)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Inscripcion (FechaInscripcion, IdEstudiante, IdCurso) VALUES (@FechaInscripcion, @IdEstudiante, @IdCurso); SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.QuerySingleAsync<int>(sql, inscripcion);
            }
        }

        public async Task<bool> UpdateAsync(Inscripcion inscripcion)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Inscripcion SET FechaInscripcion = @FechaInscripcion, IdEstudiante = @IdEstudiante, IdCurso = @IdCurso WHERE IdInscripcion = @IdInscripcion";
                var affectedRows = await connection.ExecuteAsync(sql, inscripcion);
                return affectedRows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Inscripcion WHERE IdInscripcion = @Id";
                var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
                return affectedRows > 0;
            }
        }
    }
}
