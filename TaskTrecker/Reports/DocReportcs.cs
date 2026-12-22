using Microsoft.Extensions.Logging;
using TaskTrecker.Builders;
using TaskTrecker.Repositories;

namespace TaskTrecker.Reports;

internal class DocReport
{
    private readonly IClientRepository _clientRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(IClientRepository clientRepository,
                     IEmployeeRepository employeeRepository,
                     IServiceRepository serviceRepository,
                     ILogger<DocReport> logger)
    {
        _clientRepository = clientRepository;
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _logger = logger;
    }

    public bool CreateDoc(string filePath, bool includeClients,
                          bool includeEmployees, bool includeServices)
    {
        try
        {
            var builder = new WordBuilder(filePath)
                .AddHeader("Документ со справочниками");

            if (includeClients)
                builder.AddParagraph("Клиенты").AddTable(
                    new[] { 4000, 3000 }, GetClients());

            if (includeEmployees)
                builder.AddParagraph("Сотрудники").AddTable(
                    new[] { 3000, 3000 }, GetEmployees());

            if (includeServices)
                builder.AddParagraph("Услуги").AddTable(
                    new[] { 2500, 2500 }, GetServices());

            builder.Build();
            _logger.LogInformation("Word-отчёт сформирован: {path}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Word");
            return false;
        }
    }

    private List<string[]> GetClients() =>
    [
        ["Имя", "ИНН"],
        .. _clientRepository.GetAll()
            .Select(x => new[] { x.Name, x.Inn })
    ];

    private List<string[]> GetEmployees() =>
    [
        ["Имя", "Фамилия"],
        .. _employeeRepository.GetAll()
            .Select(x => new[] { x.FirstName, x.LastName })
    ];

    private List<string[]> GetServices() =>
    [
        ["Категория", "Цена"],
        .. _serviceRepository.GetAll()
            .Select(x => new[] { x.Category.ToString(), x.Price.ToString() })
    ];
}