using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize("storekeeper")]
public class RequirementController(IRequirementAdapter adapter, ILogger<RequirementController> logger) : ControllerBase
{
	private readonly IRequirementAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<RequirementController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetRequirements(int? storekeeperId, int? productId, string? typeExecution, DateTime? startDateAccept, DateTime? endDateAccept)
	{
		_logger.LogInformation("Call method GetRequirements. Parameters: {storekeeperId}, {productId}, {typeExecution}, {startDateAccept}, {endDateAccept}", storekeeperId, productId, typeExecution, startDateAccept, endDateAccept);
		return (await _adapter.GetRequirementsAsync(storekeeperId, productId, typeExecution, startDateAccept, endDateAccept)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateRequirement(CreateRequirementRequest? createRequirementRequest)
	{
		_logger.LogInformation("Call method CreateRequirement. Parameters: {createRequirementRequest}", createRequirementRequest);
		return (await _adapter.CreateRequirementAsync(createRequirementRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateRequirement(UpdateRequirementRequest? updateRequirementRequest)
	{
		_logger.LogInformation("Call method UpdateRequirement. Parameters: {updateRequirementRequest}", updateRequirementRequest);
		return (await _adapter.UpdateRequirementAsync(updateRequirementRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetRequirementById(int id)
	{
		_logger.LogInformation("Call method GetRequirementById. Parameters: {id}", id);
		return (await _adapter.GetRequirementByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteRequirement(int id)
	{
		_logger.LogInformation("Call method DeleteRequirement. Parameters: {id}", id);
		return (await _adapter.DeleteRequirementAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{title}")]
	public async Task<IActionResult> GetRequirementByTitle(string title)
	{
		_logger.LogInformation("Call method GetRequirementByTitle. Parameters: {title}", title);
		return (await _adapter.GetRequirementByTitleAsync(title)).GetResponse(Request, Response);
	}
}