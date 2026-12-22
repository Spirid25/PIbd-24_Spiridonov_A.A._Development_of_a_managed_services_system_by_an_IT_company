using System.Collections.Generic;
using Dapper;
using Npgsql;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using TaskTrecker.Entities;

namespace TaskTrecker.Repositories.Implementations
{
    internal class ServiceRepository : IServiceRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<ServiceRepository> _logger;

        public ServiceRepository(IConnectionString connectionString, ILogger<ServiceRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public IEnumerable<Service> GetAll()
        {
            _logger.LogInformation("Получение всех услуг");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var result = connection.Query<Service>("SELECT * FROM Services");
                _logger.LogDebug("Получено: {json}", JsonConvert.SerializeObject(result));
                return result;
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка чтения"); throw; }
        }

        public Service GetById(int id)
        {
            _logger.LogInformation("Получение услуги {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                return connection.QueryFirst<Service>("SELECT * FROM Services WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка поиска"); throw; }
        }

        public void Add(Service client)
        {
            _logger.LogInformation("Добавление услуги");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(client));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "INSERT INTO Services (Price, Category) VALUES (@Price, @Category)", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка добавления"); throw; }
        }

        public void Update(Service client)
        {
            _logger.LogInformation("Обновление услуги");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "UPDATE Services SET Price = @Price, Category = @Category WHERE Id = @Id", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка обновления"); throw; }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление услуги {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute("DELETE FROM Services WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка удаления"); throw; }
        }
    }
}