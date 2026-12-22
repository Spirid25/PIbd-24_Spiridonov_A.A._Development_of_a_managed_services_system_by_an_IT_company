using System.Collections.Generic;
using Dapper;
using Npgsql;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using TaskTrecker.Entities;

namespace TaskTrecker.Repositories.Implementations
{
    internal class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(IConnectionString connectionString, ILogger<EmployeeRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public IEnumerable<Employee> GetAll()
        {
            _logger.LogInformation("Получение всех работников");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var result = connection.Query<Employee>("SELECT * FROM Employees");
                _logger.LogDebug("Получено: {json}", JsonConvert.SerializeObject(result));
                return result;
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка чтения"); throw; }
        }

        public Employee GetById(int id)
        {
            _logger.LogInformation("Получение работника {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                return connection.QueryFirst<Employee>("SELECT * FROM Employees WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка поиска"); throw; }
        }

        public void Add(Employee client)
        {
            _logger.LogInformation("Добавление работника");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(client));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "INSERT INTO Employees (FirstName, LastName) VALUES (@FirstName, @LastName)", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка добавления"); throw; }
        }

        public void Update(Employee client)
        {
            _logger.LogInformation("Обновление работника");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "UPDATE Employees SET FirstName = @FirstName, LastName = @LastName WHERE Id = @Id", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка обновления"); throw; }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление работника {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute("DELETE FROM Employees WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка удаления"); throw; }
        }
    }
}