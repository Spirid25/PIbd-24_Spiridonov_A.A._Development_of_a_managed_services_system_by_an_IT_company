using Microsoft.Extensions.Logging;
using TaskTrecker.Builders;
using TaskTrecker.Repositories;

namespace TaskTrecker.Reports;

internal class ChartReport
{
    private readonly IContractServiceRepository _contractServiceRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly ILogger<ChartReport> _logger;

    public ChartReport(IContractServiceRepository contractServiceRepository,
                       IServiceRepository serviceRepository,
                       ILogger<ChartReport> logger)
    {
        _contractServiceRepository = contractServiceRepository;
        _serviceRepository = serviceRepository;
        _logger = logger;
    }

    public bool CreateChart(string filePath, DateTime date)
    {
        try
        {
            new PdfBuilder(filePath)
                .AddHeader($"Распределение услуг за {date:dd.MM.yyyy}")
                .AddPieChart("Суммы по услугам", GetData(date))
                .Build();

            _logger.LogInformation("PDF-отчёт сформирован: {path}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании PDF");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime date)
    {
        var services = _serviceRepository.GetAll()
            .ToDictionary(s => s.Id, s => s.Category.ToString());

        return _contractServiceRepository.GetAll()
            .Where(x => x.ServiceDate.Date == date.Date)
            .GroupBy(x => x.ServiceId)
            .Select(g => (
                services.TryGetValue(g.Key, out var name) ? name : $"Услуга {g.Key}",
                (double)g.Sum(x => x.Amount)))
            .ToList();
    }
}