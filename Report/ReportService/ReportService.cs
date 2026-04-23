using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.Repositories.Worker;
using Furniture.Reports.PDF;
using Microsoft.EntityFrameworkCore;
using Report.Entity;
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
                throw new NotImplementedException();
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
                return BuildDocx($"product-{DateTime.UtcNow}.docx", "Список изделиям по выбранным планам производства", listReport);
            case FormatFile.Excel:
                return BuildExcel($"product-{DateTime.UtcNow}.xlsx", "Список изделиям по выбранным планов производства", listReport);
            default:
                throw new NotImplementedException();
        }
    }

    public ReportResult CreateMachineReport(List<int> machineIds)
    {
        var list = _dbcontext.Machines
            .Include(x => x.ProductMachines)
            .ThenInclude(x => x.Product)
            .ThenInclude(x => x.Requirements)
            .Where(x => machineIds.Contains(x.Id));

        var listReport = new ReportEntity();
        listReport.TableHeaders = ["id", "серийный номер", "название продукта", "код продукта", "требование"];
        foreach (var m in list)
        {
            if (m.ProductMachines.Count != 0)
                foreach (var p in m.ProductMachines)
                {
                    if (p.Product.Requirements.Count != 0)
                        foreach (var r in p.Product.Requirements)
                            listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, p.Product.Name, p.Product.ProductNumber, r.Title]);
                    else
                        listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, p.Product.Name, p.Product.ProductNumber, "нет требований"]);
                }
            else
                listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, "нет продукта", "нет продукта", "нет требований"]);
        }
        return BuildPDF($"machine-{DateTime.UtcNow}.pdf", "сводная таблица", listReport);
    }

    public ReportResult CreateProductionReport(List<int> productionIds)
    {
        var list = _dbcontext.Productions
            .Include(x => x.ProductionWorkpieces)
                .ThenInclude(x => x.Workpiece)
            .Include(x => x.StepExecutions)
            .Include(x => x.ProductionProducts)
                .ThenInclude(x => x.Product)
            .Where(x => productionIds.Contains(x.Id));

        var listReport = new ReportEntity();
        listReport.TableHeaders = ["id", "серийный номер", "название продукта", "код продукта", "требование"];
        //foreach (var m in list)
        //{
        //    if (m.ProductMachines.Count != 0)
        //        foreach (var p in m.ProductMachines)
        //        {
        //            if (p.Product.ProductMachines.Count != 0)
        //                foreach (var r in p.Product.Requirements)
        //                    listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, p.Product.Name, p.Product.ProductNumber, r.Title]);
        //            else
        //                listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, p.Product.Name, p.Product.ProductNumber, "нет требований"]);
        //        }
        //    else
        //        listReport.TableData.Add([m.Id.ToString(), m.SerialNumber, "нет продукта", "нет продукта", "нет требований"]);
        //}
        return BuildPDF($"product-{DateTime.UtcNow}.pdf", "сводная таблица", listReport);
    }

    private ReportResult BuildDocx(string filename, string header, List<ReportEntity> tableInfo)
    {
        WordBuilder wordBuilder = new WordBuilder();

        wordBuilder.AddHeader(header);
        foreach (var el in tableInfo)
        {
            wordBuilder/*.AddParagraph(el.HeaderBeforeTable)*/.AddTable(el.TableHeaders, el.TableData);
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

        wordBuilder.AddHeader(header,0,3);
        foreach (var el in tableInfo)
        {
            wordBuilder
                .AddParagraph(el.HeaderBeforeTable, 0)
                .AddTable(el.TableHeaders, el.TableData);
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
