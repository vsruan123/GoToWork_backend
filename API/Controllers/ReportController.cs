using API.Mail;
using API.ResponseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Report.Entity;
using Report.ReportService;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API.Controllers;

[Route("/api/[controller]/[action]")]
[ApiController]
[Authorize]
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

    //[HttpPost]
    //public async Task<IActionResult> GetProductionProductReport(List<int> ids, string formatfile)
    //{
    //    try
    //    {
    //        _logger.LogInformation("Call Method GetProductionProductReport");
    //        var result = _reportService.CreateProductionProductReport(ids, Enum.Parse<FormatFile>(formatfile));
    //        return File(result.Content, result.ContentType, result.FileName);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, ex.Message);
    //        return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
    //    }
    //}

    [HttpPost]
    [Authorize("worker")]
    public async Task<IActionResult> SendProductionReport(DateTime dateFrom, DateTime dateTo, string email)
    {
        try
        {    
            int workerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _logger.LogInformation("Call Method SendProductionReport");
            var result = _reportService.CreateProductionReport(workerId, dateFrom, dateTo);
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
    [Authorize("worker")]
    public async Task<IActionResult> GetProductionReport(DateTime dateFrom, DateTime dateTo)
    {
        try
        {
            int workerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _logger.LogInformation("Call Method GetProductionReport");
            var result = _reportService.CreateProductionReport(workerId, dateFrom, dateTo);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    [Authorize("storekeeper")]
    public async Task<IActionResult> SendMachineReport(DateTime dateFrom, DateTime dateTo, string email)
    {
        try
        {
            int storekeeperId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _logger.LogInformation("Call Method SendMachineReport");
            var result = _reportService.CreateMachineReport(storekeeperId, dateFrom, dateTo);
            await _mailService.Send(email, "Отчет по станкам", result.Content, result.FileName);
            return OperationResponse.NoContent().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }

    [HttpPost]
    [Authorize("storekeeper")]
    public async Task<IActionResult> GetMachineReport(DateTime dateFrom, DateTime dateTo)
    {
        try
        {
            int storekeeperId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _logger.LogInformation("Call Method GetMachineReport");
            var result = _reportService.CreateMachineReport(storekeeperId, dateFrom, dateTo);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.InternalServerError(ex.Message).GetResponse(Request, Response);
        }
    }
}
