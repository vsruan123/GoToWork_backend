using API.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using Report.Entity;
using Report.ReportService;

namespace API.Controllers;

[Route("/api/[controller]/[action]")]
[ApiController]
public class ReportController(IReportService reportService, ILogger<ReportController> logger) : ControllerBase
{
    private IReportService _reportService = reportService;
    private ILogger<ReportController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> GetProductProductionReport(List<int> ids, string formatfile)
    {
        try
        {
            _logger.LogInformation("Call Method GetProductProductionReport");
            var result = _reportService.CreateProductProductionReport(ids, Enum.Parse<FormatFile>(formatfile));
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex) {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    public async Task<IActionResult> GetProductionProductReport(List<int> ids, string formatfile)
    {
        try
        {
            _logger.LogInformation("Call Method GetProductionProductReport");
            var result = _reportService.CreateProductionProductReport(ids, Enum.Parse<FormatFile>(formatfile));
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    public async Task<IActionResult> GetMachineReportReport(List<int> ids)
    {
        try
        {
            _logger.LogInformation("Call Method GetMachineReportReport");
            var result = _reportService.CreateMachineReport(ids);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }
    
}
