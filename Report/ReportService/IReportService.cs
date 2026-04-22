using Report.Entity;

namespace Report.ReportService;

public interface IReportService
{
    public ReportResult CreateProductProductionReport(List<int> productIds, FormatFile format);
    public ReportResult CreateProductionProductReport(List<int> productionIds, FormatFile format);
    public ReportResult CreateMachineReport(List<int> productionIds);
}
