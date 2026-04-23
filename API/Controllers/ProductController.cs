using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize]
public class ProductController(IProductAdapter adapter, ILogger<ProductController> logger) : ControllerBase
{
	private readonly IProductAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<ProductController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetProducts(int? storekeeperId)
	{
		_logger.LogInformation("Call method GetProducts. Parameters: {storekeeperId}", storekeeperId);
		return (await _adapter.GetProductsAsync(storekeeperId)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateProduct(CreateProductRequest? createProductRequest)
	{
		_logger.LogInformation("Call method CreateProduct. Parameters: {createProductRequest}", createProductRequest);
		return (await _adapter.CreateProductAsync(createProductRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateProduct(UpdateProductRequest? updateProductRequest)
	{
		_logger.LogInformation("Call method UpdateProduct. Parameters: {updateProductRequest}", updateProductRequest);
		return (await _adapter.UpdateProductAsync(updateProductRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetProductById(int id)
	{
		_logger.LogInformation("Call method GetProductById. Parameters: {id}", id);
		return (await _adapter.GetProductByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteProduct(int id)
	{
		_logger.LogInformation("Call method DeleteProduct. Parameters: {id}", id);
		return (await _adapter.DeleteProductAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{name}")]
	public async Task<IActionResult> GetProductByName(string name)
	{
		_logger.LogInformation("Call method GetProductByName. Parameters: {name}", name);
		return (await _adapter.GetProductByNameAsync(name)).GetResponse(Request, Response);
	}

	[HttpGet("{productNumber}")]
	public async Task<IActionResult> GetProductByNumber(string productNumber)
	{
		_logger.LogInformation("Call method GetProductByNumber. Parameters: {productNumber}", productNumber);
		return (await _adapter.GetProductByNumberAsync(productNumber)).GetResponse(Request, Response);
	}

    [HttpPost]
    public async Task<IActionResult> LinkToProduction(CreateProductionProductRequest? createProductionProductRequest)
    {
        _logger.LogInformation("Call method LinkToProduction. Parameters: {productNumber}", createProductionProductRequest);
        return (await _adapter.LinkProductionToProductAsync(createProductionProductRequest)).GetResponse(Request, Response);
    }
}