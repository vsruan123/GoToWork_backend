using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
[Authorize("worker")]
public class WorkpieceController(IWorkpieceAdapter adapter, ILogger<WorkpieceController> logger) : ControllerBase
{
	private readonly IWorkpieceAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<WorkpieceController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetWorkpieces(int? workerId, string? material)
	{
		_logger.LogInformation("Call method GetWorkpieces. Parameters: {workerId}, {material}", workerId, material);
		return (await _adapter.GetWorkpiecesAsync(workerId, material)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateWorkpiece(CreateWorkpieceRequest? createWorkpieceRequest)
	{
		_logger.LogInformation("Call method CreateWorkpiece. Parameters: {createWorkpieceRequest}", createWorkpieceRequest);
		return (await _adapter.CreateWorkpieceAsync(createWorkpieceRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateWorkpiece(UpdateWorkpieceRequest? updateWorkpieceRequest)
	{
		_logger.LogInformation("Call method UpdateWorkpiece. Parameters: {updateWorkpieceRequest}", updateWorkpieceRequest);
		return (await _adapter.UpdateWorkpieceAsync(updateWorkpieceRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetWorkpieceById(int id)
	{
		_logger.LogInformation("Call method GetWorkpieceById. Parameters: {id}", id);
		return (await _adapter.GetWorkpieceByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteWorkpiece(int id)
	{
		_logger.LogInformation("Call method DeleteWorkpiece. Parameters: {id}", id);
		return (await _adapter.DeleteWorkpieceAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{name}")]
	public async Task<IActionResult> GetWorkpieceByName(string name)
	{
		_logger.LogInformation("Call method GetWorkpieceByName. Parameters: {name}", name);
		return (await _adapter.GetWorkpieceByNameAsync(name)).GetResponse(Request, Response);
	}
}