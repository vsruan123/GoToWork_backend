using Report.Entity;

namespace Report.ReportService;

public interface IReportService
{
    public ReportResult CreateProductProductionReport(List<int> productIds, FormatFile format);
    public ReportResult CreateProductionProductReport(List<int> productionIds, FormatFile format);
    public ReportResult CreateMachineReport(List<int> machineIds, DateTime? fromDate = null, DateTime? toDate = null);
    public ReportResult CreateProductionReport(List<int> productionIds);
}