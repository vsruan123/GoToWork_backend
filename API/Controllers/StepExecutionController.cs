using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize("worker")]
public class StepExecutionController(IStepExecutionAdapter adapter, ILogger<StepExecutionController> logger) : ControllerBase
{
	private readonly IStepExecutionAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<StepExecutionController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetStepExecutions(int? workerId)
	{
		_logger.LogInformation("Call method GetStepExecutions. Parameters: {workerId}", workerId);
		return (await _adapter.GetStepExecutionsAsync(workerId)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateStepExecution(CreateStepExecutionRequest? createStepExecutionRequest)
	{
		_logger.LogInformation("Call method CreateStepExecution. Parameters: {createStepExecutionRequest}", createStepExecutionRequest);
		return (await _adapter.CreateStepExecutionAsync(createStepExecutionRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateStepExecution(UpdateStepExecutionRequest? updateStepExecutionRequest)
	{
		_logger.LogInformation("Call method UpdateStepExecution. Parameters: {updateStepExecutionRequest}", updateStepExecutionRequest);
		return (await _adapter.UpdateStepExecutionAsync(updateStepExecutionRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetStepExecutionById(int id)
	{
		_logger.LogInformation("Call method GetStepExecutionById. Parameters: {id}", id);
		return (await _adapter.GetStepExecutionByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteStepExecution(int id)
	{
		_logger.LogInformation("Call method DeleteStepExecution. Parameters: {id}", id);
		return (await _adapter.DeleteStepExecutionAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{name}")]
	public async Task<IActionResult> GetStepExecutionByName(string name)
	{
		_logger.LogInformation("Call method GetStepExecutionByName. Parameters: {name}", name);
		return (await _adapter.GetStepExecutionByNameAsync(name)).GetResponse(Request, Response);
	}
}