using API.Mail;
using API.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using Report.Entity;
using Report.ReportService;

namespace API.Controllers;

[Route("/api/[controller]/[action]")]
[ApiController]
public class ReportController(IReportService reportService, ILogger<ReportController> logger, IMailService mailService) : ControllerBase
{
    private IReportService _reportService = reportService;
    private ILogger<ReportController> _logger = logger;
    private IMailService _mailService = mailService;

    [HttpPost]
    public async Task<IActionResult> GetProductProductionReport(List<int> ids, string formatfile)
    {
        try
        {
            _logger.LogInformation("Call Method GetProductProductionReport");
            var result = _reportService.CreateProductProductionReport(ids, Enum.Parse<FormatFile>(formatfile));
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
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
    public async Task<IActionResult> SendProductionProductReport(List<int> ids, string email)
    {
        try
        {
            _logger.LogInformation("Call Method SendProductionProductReport");
            var result = _reportService.CreateProductionReport(ids);
            await _mailService.Send(email, "Отчет по производствам", result.Content, result.FileName);
            return OperationResponse.NoContent().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    public async Task<IActionResult> SendMachineReport(List<int> ids, string email, DateTime? fromDate = null, DateTime? toDate = null)
    {
        try
        {
            _logger.LogInformation("Call Method SendMachineReport");
            var result = _reportService.CreateMachineReport(ids, fromDate, toDate);
            await _mailService.Send(email, "Отчёт по станкам", result.Content, result.FileName);
            return OperationResponse.NoContent().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    public async Task<IActionResult> GetMachineReport(List<int> ids, DateTime? fromDate = null, DateTime? toDate = null)
    {
        try
        {
            _logger.LogInformation("Call Method GetMachineReport");
            var result = _reportService.CreateMachineReport(ids, fromDate, toDate);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }
}