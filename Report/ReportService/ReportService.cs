using Furniture.Reports.PDF;
using Microsoft.EntityFrameworkCore;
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
            .Where(x => productIds.Contains(x.Id))
            .ToList();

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
                    x.DateEnd == null ? "не установлена" : x.DateEnd.ToString()
                })
                .ToList()
        }).ToList();

        switch (format)
        {
            case FormatFile.Docx:
                return BuildDocx($"production-{DateTime.UtcNow:yyyyMMddHHmmss}.docx", "Список планов производства по выбранным изделиям", listReport);
            case FormatFile.Excel:
                return BuildExcel($"production-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx", "Список планов производства по выбранным изделиям", listReport);
            default:
                throw new WrongFormatFileException();
        }
    }

    public ReportResult CreateProductionProductReport(List<int> productionIds, FormatFile format)
    {
        var listRepo = _dbcontext.Productions
            .Include(x => x.ProductionProducts)
            .ThenInclude(x => x.Product)
            .Where(x => productionIds.Contains(x.Id))
            .ToList();

        var listReport = listRepo.Select(el => new ReportEntity()
        {
            HeaderBeforeTable = $"Номер производства {el.ProductionNumber}",
            TableHeaders = new List<string>() { "id", "название", "код продукта", "описание" },
            TableData = el.ProductionProducts
                .Select(x => x.Product)
                .Select(x => new List<string> {
                    x.Id.ToString(),
                    x.Name,
                    x.ProductNumber,
                    x.Description
                })
                .ToList()
        }).ToList();

        switch (format)
        {
            case FormatFile.Docx:
                return BuildDocx($"product-{DateTime.UtcNow:yyyyMMddHHmmss}.docx", "Список изделиям по выбранным планам производства", listReport);
            case FormatFile.Excel:
                return BuildExcel($"product-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx", "Список изделиям по выбранным планов производства", listReport);
            default:
                throw new WrongFormatFileException();
        }
    }

    public ReportResult CreateMachineReport(List<int> machineIds, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _dbcontext.Machines
            .Include(x => x.ProductMachines)
            .ThenInclude(x => x.Product)
            .ThenInclude(x => x.Requirements)
            .Where(x => machineIds.Contains(x.Id));

        if (fromDate.HasValue)
            query = query.Where(x => x.CreatedAt >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(x => x.CreatedAt <= toDate.Value);

        var list = query.ToList();

        var listReport = new ReportEntity();
        listReport.TableHeaders = ["id", "серийный номер", "дата создания", "название продукта", "код продукта", "требование"];

        foreach (var m in list)
        {
            if (m.ProductMachines.Count != 0)
                foreach (var p in m.ProductMachines)
                {
                    if (p.Product.Requirements.Count != 0)
                        foreach (var r in p.Product.Requirements)
                            listReport.TableData.Add([
                                m.Id.ToString(),
                                m.SerialNumber,
                                m.CreatedAt.ToString("yyyy-MM-dd"),
                                p.Product.Name,
                                p.Product.ProductNumber,
                                r.Title
                            ]);
                    else
                        listReport.TableData.Add([
                            m.Id.ToString(),
                            m.SerialNumber,
                            m.CreatedAt.ToString("yyyy-MM-dd"),
                            p.Product.Name,
                            p.Product.ProductNumber,
                            "нет требований"
                        ]);
                }
            else
                listReport.TableData.Add([
                    m.Id.ToString(),
                    m.SerialNumber,
                    m.CreatedAt.ToString("yyyy-MM-dd"),
                    "нет продукта",
                    "нет продукта",
                    "нет требований"
                ]);
        }
        return BuildPDF($"machine-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf", "сводная таблица", listReport);
    }

    public ReportResult CreateProductionReport(List<int> productionIds)
    {
        var productionsList = _dbcontext.Productions
            .Where(x => productionIds.Contains(x.Id))
            .ToList();

        var productions = productionsList.Select(x => new List<string> {
            x.Id.ToString(),
            x.ProductionNumber,
            x.DateStart.ToString(),
            x.DateEnd == null ? "не установлена" : x.DateEnd.ToString()
        }).ToList();

        var stepList = _dbcontext.StepExecutions
            .Where(x => productionIds.Contains(x.ProductionId))
            .ToList();

        var stepExecution = stepList.Select(x => new List<string> {
            x.Id.ToString(),
            x.Name,
            x.Description,
            x.DateStart.ToString(),
            x.DateEnd == null ? "не установлена" : x.DateEnd.ToString()
        }).ToList();

        var workpiecesId = _dbcontext.ProductionWorkpieces
            .Where(x => productionIds.Contains(x.ProductionId))
            .Select(x => x.WorkpieceId)
            .ToList();

        var workpieces = _dbcontext.Workpieces
            .Where(x => workpiecesId.Contains(x.Id))
            .Select(x => new List<string> {
                x.Id.ToString(),
                x.Name,
                x.Material.ToString()
            })
            .ToList();

        List<string> ProductionHeaders = ["id", "номер производства", "дата начала", "дата конца"];
        List<string> stepExecutionHeaders = ["id", "название этапа производства", "описание", "дата начала", "дата конца"];
        List<string> WorkpieceHeaders = ["id", "название заготовки", "материал"];

        PdfBuilder pdfBuilder = new PdfBuilder();
        pdfBuilder.AddHeader("Производства");
        pdfBuilder.AddTable(ProductionHeaders, productions);
        pdfBuilder.AddHeader("этапы выполнения");
        pdfBuilder.AddTable(stepExecutionHeaders, stepExecution);
        pdfBuilder.AddHeader("заготовки");
        pdfBuilder.AddTable(WorkpieceHeaders, workpieces);

        return new ReportResult
        {
            Content = pdfBuilder.Build(),
            FileName = $"production-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf",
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
            if (el.TableData.Count != 0)
                wordBuilder.AddTable(el.TableHeaders, el.TableData);
            else
                wordBuilder.AddParagraph("нет необходимых сущностей");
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
        ExcelBuilder excelBuilder = new ExcelBuilder();
        excelBuilder.AddHeader(header, 0, 5);
        foreach (var el in tableInfo)
        {
            excelBuilder.AddParagraph(header, 0);
            if (el.TableData.Count != 0)
                excelBuilder.AddTable(el.TableHeaders, el.TableData);
            else
                excelBuilder.AddParagraph("нет необходимых сущностей", 0);
            excelBuilder.AddParagraph("", 0);
        }
        return new ReportResult
        {
            Content = excelBuilder.Build(),
            FileName = filename,
            ContentType = "application/xlsx"
        };
    }

    private ReportResult BuildPDF(string filename, string header, ReportEntity tableInfo)
    {
        PdfBuilder pdfBuilder = new PdfBuilder();
        pdfBuilder.AddHeader(header);
        pdfBuilder.AddTable(tableInfo.TableHeaders, tableInfo.TableData);
        return new ReportResult
        {
            Content = pdfBuilder.Build(),
            FileName = filename,
            ContentType = "application/pdf"
        };
    }
}