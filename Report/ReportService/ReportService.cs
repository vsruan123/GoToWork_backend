using Furniture.Reports.PDF;
using Microsoft.EntityFrameworkCore;
using Model.Enum;
using Report.Entity;
using Report.Exceptions;
using Report.ReportBuilders;
using Repository;

namespace Report.ReportService;

public class ReportService(ApplicationDbContext dbcontext) : IReportService
{
    private readonly ApplicationDbContext _dbcontext = dbcontext;

    public ReportResult CreateProductProductionReport(List<int> productIds, FormatFile format)
    {
        var listRepo = _dbcontext.Products
            .Include(x => x.ProductionProducts)
            .ThenInclude(x => x.Production)
            .Where(x => productIds.Contains(x.Id));

        var listReport = listRepo.Select(el => new ReportEntity()
        {
            HeaderBeforeTable = $"Наименование товара {el.Name}",
            TableHeaders = new List<string>() { "id", "номер производства", "дата начала", "дата конца" },
            TableData = el.ProductionProducts
                .Select(x => x.Production)
                .Select(x => new List<string> {
                    x.Id.ToString(),
                    x.ProductionNumber,
                    x.DateStart.ToString(),
                    x.DateEnd.HasValue ? x.DateEnd.Value.ToString() : "не установлена"
                    })
                .ToList()
        }).ToList();


        switch (format)
        {
            case FormatFile.Docx:
                return BuildDocx($"production-{DateTime.UtcNow}.docx", "Список планов производства по выбранным изделиям", listReport);
            case FormatFile.Excel:
                return BuildExcel($"production-{DateTime.UtcNow}.xlsx", "Список планов производства по выбранным изделиям", listReport);
            default:
                throw new WrongFormatFileException();
        }
    }

    public ReportResult CreateProductionProductReport(List<int> productionIds, FormatFile format)
    {
        var listRepo = _dbcontext.Productions
            .Include(x => x.ProductionProducts)
            .ThenInclude(x => x.Product)
            .Where(x => productionIds.Contains(x.Id));

        var listReport = listRepo.Select(el => new ReportEntity()
        {
            HeaderBeforeTable = $"Номер производства {el.ProductionNumber}",
            TableHeaders = new List<string>() { "id", "название", "код продукта", "описание" },
            TableData = el.ProductionProducts
                .Select(x => x.Product)
                .Select(x => new List<string> { x.Id.ToString(), x.Name, x.ProductNumber, x.Description })
                .ToList()
        }).ToList();

        switch (format)
        {
            case FormatFile.Docx:
                return BuildDocx($"product-{DateTime.UtcNow}.docx", "Список изделий по выбранным планам производства", listReport);
            case FormatFile.Excel:
                return BuildExcel($"product-{DateTime.UtcNow}.xlsx", "Список изделий по выбранным планов производства", listReport);
            default:
                throw new WrongFormatFileException();
        }
    }

    public ReportResult CreateMachineReport(int storekeeperId, DateTime dateFrom, DateTime dateTo)
    {
        var machines = _dbcontext.Machines.Where(x =>
                (x.DateCreation >= dateFrom) && (x.DateCreation <= dateTo) && (x.StorekeeperId == storekeeperId)
            );
        var machinesTable = machines.Select(x =>
                new List<string> { x.Id.ToString(), x.SerialNumber, ((MachineStatus)x.Status).ToString(), ((MaterialType)x.Material).ToString() }
            );
        var machinesIds = machines.Select(x => x.Id);
        var productIds = _dbcontext.ProductMachines.Where(x => machinesIds.Contains(x.MachineId)).Select(x => x.ProductId);
        var products = _dbcontext.Products.Where(x => productIds.Contains(x.Id));
        var productTable = products.Select(x => new List<string> { x.Id.ToString(), x.Name, x.ProductNumber, x.Description });
        var requirementsId = _dbcontext.Requirements.Where(x => productIds.Contains(x.ProductId)).Select(x => x.Id);
        var requirementsTable = _dbcontext.Requirements.Where(x => requirementsId.Contains(x.Id))
            .Select(x => new List<string> { x.Id.ToString(), x.Title, x.Description, ((TypeExecution)x.TypeExecution).ToString(), x.DateAccepted.ToString() });

        string filename = $"machine-{DateTime.UtcNow}.pdf";

        List<string> MachineHeaders = ["id", "серийный номер", "статус станка", "материал"];
        List<string> productHeaders = ["id", "название", "номер продукта", "описание"];
        List<string> requirementHeaders = ["id", "название", "описание", "вид исполнения", "дата принятия"];


        PdfBuilder pdfBuilder = new PdfBuilder();

        pdfBuilder.AddHeader("Станки");
        pdfBuilder.AddTable(MachineHeaders, machinesTable.ToList());
        pdfBuilder.AddHeader("Изделия");
        pdfBuilder.AddTable(productHeaders, productTable.ToList());
        pdfBuilder.AddHeader("Требования");
        pdfBuilder.AddTable(requirementHeaders, requirementsTable.ToList());

        return new ReportResult
        {
            Content = pdfBuilder.Build(),
            FileName = $"machine-{DateTime.UtcNow}.pdf",
            ContentType = "application/pdf"
        };
    }

    public ReportResult CreateProductionReport(int workerId, DateTime dateFrom, DateTime dateTo)
    {
        var productions = _dbcontext.Productions.Where(x =>
                (x.DateCreation >= dateFrom) && (x.DateCreation <= dateTo) && (x.WorkerId == workerId)
            )
            ;
        var productionsTable = productions.Select(x =>
                new List<string> { x.Id.ToString(), x.ProductionNumber, x.DateStart.ToString(), x.DateEnd.ToString() ?? "не установлена" }
            );
        var productionIds = productions.Select(x => x.Id);
        var stepExecutionTable = _dbcontext.StepExecutions.Where(x => productionIds.Contains(x.ProductionId)).Select(x => new List<string> { x.Id.ToString(), x.Name, x.Description, x.DateStart.ToString(), x.DateEnd.ToString() ?? "не установлена" });
        var workpiecesId = _dbcontext.ProductionWorkpieces.Where(x => productionIds.Contains(x.ProductionId)).Select(x => x.WorkpieceId);
        var workpiecesTable = _dbcontext.Workpieces.Where(x => workpiecesId.Contains(x.Id)).Select(x => new List<string> { x.Id.ToString(), x.Name, x.Material.ToString() });

        string filename = $"machine-{DateTime.UtcNow}.pdf";

        List<string> ProductionHeaders = ["id", "номер производства", "дата начала", "дата конца"];
        List<string> stepExecutionHeaders = ["id", "название этапа производства", "описание", "дата начала", "дата конца"];
        List<string> WorkpieceHeaders = ["id", "название зааготовки", "материал"];


        PdfBuilder pdfBuilder = new PdfBuilder();

        pdfBuilder.AddHeader("Производства");
        pdfBuilder.AddTable(ProductionHeaders, productionsTable.ToList());
        pdfBuilder.AddHeader("этапы выполнения");
        pdfBuilder.AddTable(stepExecutionHeaders, stepExecutionTable.ToList());
        pdfBuilder.AddHeader("заготовки");
        pdfBuilder.AddTable(WorkpieceHeaders, workpiecesTable.ToList());

        return new ReportResult
        {
            Content = pdfBuilder.Build(),
            FileName = $"production-{DateTime.UtcNow}.pdf",
            ContentType = "application/pdf"
        };
    }

    private ReportResult BuildDocx(string filename, string header, List<ReportEntity> tableInfo)
    {
        WordBuilder wordBuilder = new WordBuilder();

        wordBuilder.AddHeader(header);
        foreach (var el in tableInfo)
        {
            wordBuilder.AddParagraph(el.HeaderBeforeTable);
            if (el.TableData.Count != 0) wordBuilder.AddTable(el.TableHeaders, el.TableData);
            else wordBuilder.AddParagraph("нет необходимых сущностей");
            wordBuilder.AddParagraph("");
        }

        return new ReportResult
        {
            Content = wordBuilder.Build(),
            FileName = filename,
            ContentType = "application/docx"
        };
    }

    private ReportResult BuildExcel(string filename, string header, List<ReportEntity> tableInfo)
    {
        ExcelBuilder wordBuilder = new ExcelBuilder();

        wordBuilder.AddHeader(header,0,5);
        foreach (var el in tableInfo)
        {
            wordBuilder.AddParagraph(header, 0);
            if (el.TableData.Count != 0) wordBuilder.AddTable(el.TableHeaders, el.TableData);
            else wordBuilder.AddParagraph("нет необходимых сущностей",0);
            wordBuilder.AddParagraph("", 0);
        }

        return new ReportResult
        {
            Content = wordBuilder.Build(),
            FileName = filename,
            ContentType = "application/xlsx"
        };
    }

    private ReportResult BuildPDF(string filename, string header, ReportEntity tableInfo)
    {
        PdfBuilder wordBuilder = new PdfBuilder();

        wordBuilder.AddHeader(header);
        wordBuilder
            .AddTable(tableInfo.TableHeaders, tableInfo.TableData);

        return new ReportResult
        {
            Content = wordBuilder.Build(),
            FileName = filename,
            ContentType = "application/pdf"
        };
    }
}
