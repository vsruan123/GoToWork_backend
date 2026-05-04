using Report.Entity;

namespace Report.ReportService;

public interface IReportService
{
    public ReportResult CreateProductProductionReport(List<int> productIds, FormatFile format);
    //public ReportResult CreateProductionProductReport(List<int> productionIds, FormatFile format);
    public ReportResult CreateMachineReport(int storekeeperId, DateTime dateFrom, DateTime dateTo);
    public ReportResult CreateProductionReport(int workerId, DateTime dateFrom, DateTime dateTo);
}
