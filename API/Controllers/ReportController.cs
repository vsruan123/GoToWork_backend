using API.Mail;
using API.ResponseModels;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Report.Entity;
using Report.ReportService;
using System.Security.Claims;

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
    public async Task<IActionResult> SendProductionProductReport(List<int> ids, string email)
    {
        try
        {    
            _logger.LogInformation("Call Method GetProductionProductReport");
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
    public async Task<IActionResult> SendMachineReport(List<int> ids, string email)
    {
        try
        {
            _logger.LogInformation("Call Method GetMachineReportReport");
            //Console.WriteLine(User.FindFirst(ClaimTypes.Name)!.Value);
            var result = _reportService.CreateMachineReport(ids);
            await _mailService.Send(email, "Отчет по станкам", result.Content, result.FileName);
            return OperationResponse.NoContent().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }
    
}
