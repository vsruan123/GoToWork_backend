using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
// [Authorize("worker")] 
[AllowAnonymous]  
public class ProductionController(IProductionAdapter adapter, ILogger<ProductionController> logger) : ControllerBase
{
    private readonly IProductionAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

    private readonly ILogger<ProductionController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    [HttpGet]
    public async Task<IActionResult> GetProductions(int? workerId)
    {
        _logger.LogInformation("Call method GetProductions. Parameters: {workerId}", workerId);
        return (await _adapter.GetProductionsAsync(workerId)).GetResponse(Request, Response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduction(CreateProductionRequest? createProductionRequest)
    {
        _logger.LogInformation("Call method CreateProduction. Parameters: {createProductionRequest}", createProductionRequest);
        return (await _adapter.CreateProductionAsync(createProductionRequest)).GetResponse(Request, Response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduction(UpdateProductionRequest? updateProductionRequest)
    {
        _logger.LogInformation("Call method UpdateProduction. Parameters: {updateProductionRequest}", updateProductionRequest);
        return (await _adapter.UpdateProductionAsync(updateProductionRequest)).GetResponse(Request, Response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductionById(int id)
    {
        _logger.LogInformation("Call method GetProductionById. Parameters: {id}", id);
        return (await _adapter.GetProductionByIdAsync(id)).GetResponse(Request, Response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduction(int id)
    {
        _logger.LogInformation("Call method DeleteProduction. Parameters: {id}", id);
        return (await _adapter.DeleteProductionAsync(id)).GetResponse(Request, Response);
    }

    [HttpGet("{productionNumber}")]
    public async Task<IActionResult> GetProductionByNumber(string productionNumber)
    {
        _logger.LogInformation("Call method GetProductionByNumber. Parameters: {productionNumber}", productionNumber);
        return (await _adapter.GetProductionByNumberAsync(productionNumber)).GetResponse(Request, Response);
    }

    [HttpPost]
    public async Task<IActionResult> LinkProductionToProduct(CreateProductionProductRequest? createProductionProductRequest)
    {
        _logger.LogInformation("Call method LinkProductionToProduct. Parameters: {createProductionProductRequest}", createProductionProductRequest);
        return (await _adapter.LinkProductionToProductAsync(createProductionProductRequest)).GetResponse(Request, Response);
    }
}