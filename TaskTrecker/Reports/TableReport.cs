using Microsoft.Extensions.Logging;
using TaskTrecker.Builders;
using TaskTrecker.Repositories;

namespace TaskTrecker.Reports;

internal class TableReport
{
    private readonly IContractServiceRepository _contractServiceRepository;
    private readonly ILogger<TableReport> _logger;

    private static readonly string[] Header = ["Договор", "Дата", "Стоимость услуги по договору"];

    public TableReport(IContractServiceRepository contractServiceRepository,
                       ILogger<TableReport> logger)
    {
        _contractServiceRepository = contractServiceRepository;
        _logger = logger;
    }

    public bool CreateTable(string filePath, int serviceId,
                            DateTime start, DateTime end)
    {
        try
        {
            new ExcelBuilder(filePath)
                .AddHeader("Сводка по услугам", 0, 3)
                .AddParagraph($"за период {start:dd.MM.yyyy} — {end:dd.MM.yyyy}", 0)
                .AddTable([20, 15, 15], GetData(serviceId, start, end))
                .Build();

            _logger.LogInformation("Excel-отчёт сформирован: {path}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Excel");
            return false;
        }
    }

    private List<string[]> GetData(int serviceId, DateTime start, DateTime end)
    {
        var data = _contractServiceRepository
            .GetByService(serviceId, start, end)
            .OrderBy(x => x.ServiceDate)
            .ToList();

        return
        [
            Header,
            .. data.Select(x => new[]
            {
                x.ContractId.ToString(),
                x.ServiceDate.ToString("dd.MM.yyyy"),
                x.Amount.ToString("F2")
            }),
            ["Итого", "", data.Sum(x => x.Amount).ToString("F2")]
        ];
    }
}