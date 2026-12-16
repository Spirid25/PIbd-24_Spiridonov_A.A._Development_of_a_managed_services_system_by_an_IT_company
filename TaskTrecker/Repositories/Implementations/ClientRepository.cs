using System.Collections.Generic;
using Dapper;
using Npgsql;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using TaskTrecker.Entities;

namespace TaskTrecker.Repositories.Implementations
{
    internal class ClientRepository : IClientRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<ClientRepository> _logger;

        public ClientRepository(IConnectionString connectionString, ILogger<ClientRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public IEnumerable<Client> GetAll()
        {
            _logger.LogInformation("Получение всех клиентов");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var result = connection.Query<Client>("SELECT * FROM Clients");
                _logger.LogDebug("Получено: {json}", JsonConvert.SerializeObject(result));
                return result;
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка чтения"); throw; }
        }

        public Client GetById(int id)
        {
            _logger.LogInformation("Получение клиента {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                return connection.QueryFirst<Client>("SELECT * FROM Clients WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка поиска"); throw; }
        }

        public void Add(Client client)
        {
            _logger.LogInformation("Добавление клиента");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(client));
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "INSERT INTO Clients (Name, Inn) VALUES (@Name, @Inn)", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка добавления"); throw; }
        }

        public void Update(Client client)
        {
            _logger.LogInformation("Обновление клиента");
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute(
                    "UPDATE Clients SET Name = @Name, Inn = @Inn WHERE Id = @Id", client);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка обновления"); throw; }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление клиента {id}", id);
            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Execute("DELETE FROM Clients WHERE Id = @id", new { id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка удаления"); throw; }
        }
    }
}