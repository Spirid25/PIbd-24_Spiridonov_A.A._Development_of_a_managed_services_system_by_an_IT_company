using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Dapper;
using Npgsql;
using TaskTrecker.Entities;
using TaskTrecker.Repositories;

internal class ContractRepository : IContractRepository
{
    private readonly IConnectionString _connectionString;
    private readonly ILogger<ContractRepository> _logger;

    public ContractRepository(IConnectionString connectionString, ILogger<ContractRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public IEnumerable<Contract> GetAll()
    {
        _logger.LogInformation("Получение всех договоров");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            return connection.Query<Contract>("SELECT * FROM Contracts");
        }
        catch (Exception ex) { _logger.LogError(ex, "Ошибка чтения"); throw; }
    }

    public void Add(Contract contract)
    {
        _logger.LogInformation("Добавление договора");
        using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            var clientExists = connection.ExecuteScalar<bool>(
                "SELECT EXISTS(SELECT 1 FROM Clients WHERE Id = @ClientId)",
                new { contract.ClientId }, transaction);

            if (!clientExists)
                throw new InvalidOperationException($"Клиент {contract.ClientId} не найден");

            var employeeExists = connection.ExecuteScalar<bool>(
                "SELECT EXISTS(SELECT 1 FROM Employees WHERE Id = @EmployeeId)",
                new { contract.EmployeeId }, transaction);

            if (!employeeExists)
                throw new InvalidOperationException($"Работник {contract.EmployeeId} не найден");

            connection.Execute(
                "INSERT INTO Contracts (ClientId, EmployeeId, Status) VALUES (@ClientId, @EmployeeId, @Status)",
                contract, transaction);

            transaction.Commit();
        }
        catch (Exception ex)
        {
        
            _logger.LogError(ex, "Ошибка добавления договора");
            throw;
        }
    }
}