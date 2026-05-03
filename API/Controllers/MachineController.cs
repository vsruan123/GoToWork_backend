using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize("storekeeper")]
public class MachineController : ControllerBase
{
    private readonly IMachineAdapter _adapter;
    private readonly ILogger<MachineController> _logger;

    public MachineController(IMachineAdapter adapter, ILogger<MachineController> logger)
    {
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet]
    public async Task<IActionResult> GetMachines(int? storekeeperId, string? status, string? typeMaterial)
    {
        _logger.LogInformation("Call method GetMachines. Parameters: {storekeeperId}, {status}, {typeMaterial}", storekeeperId, status, typeMaterial);
        return (await _adapter.GetMachinesAsync(storekeeperId, status, typeMaterial)).GetResponse(Request, Response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMachine(CreateMachineRequest? createMachineRequest)
    {
        _logger.LogInformation("Call method CreateMachine. Parameters: {createMachineRequest}", createMachineRequest);
        return (await _adapter.CreateMachineAsync(createMachineRequest)).GetResponse(Request, Response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateMachine(UpdateMachineRequest? updateMachineRequest)
    {
        _logger.LogInformation("Call method UpdateMachine. Parameters: {updateMachineRequest}", updateMachineRequest);
        return (await _adapter.UpdateMachineAsync(updateMachineRequest)).GetResponse(Request, Response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMachineById(int id)
    {
        _logger.LogInformation("Call method GetMachineById. Parameters: {id}", id);
        return (await _adapter.GetMachineByIdAsync(id)).GetResponse(Request, Response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMachine(int id)
    {
        _logger.LogInformation("Call method DeleteMachine. Parameters: {id}", id);
        return (await _adapter.DeleteMachineAsync(id)).GetResponse(Request, Response);
    }

    [HttpGet("{serialNumber}")]
    public async Task<IActionResult> GetMachineBySerialNumber(string serialNumber)
    {
        _logger.LogInformation("Call method GetMachineBySerialNumber. Parameters: {serialNumber}", serialNumber);
        return (await _adapter.GetMachineBySerialNumberAsync(serialNumber)).GetResponse(Request, Response);
    }

    [HttpPost]
    public async Task<IActionResult> LinkMachineToProduction(CreateMachineProductionRequest? request)
    {
        _logger.LogInformation("Call method LinkMachineToProduction. Parameters: {request}", request);
        return (await _adapter.LinkMachineToProductionAsync(request)).GetResponse(Request, Response);
    }
}