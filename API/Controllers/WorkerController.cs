using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
//[Authorize]
public class WorkerController(IWorkerAdapter adapter, ILogger<WorkerController> logger) : ControllerBase
{
	private readonly IWorkerAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<WorkerController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetWorkers(string? isDelete)
	{
		_logger.LogInformation("Call method GetWorkers. Parameters: {isDelete}", isDelete);
		return (await _adapter.GetWorkersAsync(isDelete)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateWorker(CreateWorkerRequest? createWorkerRequest)
	{
		_logger.LogInformation("Call method CreateWorker. Parameters: {createWorkerRequest}", createWorkerRequest);
		return (await _adapter.CreateWorkerAsync(createWorkerRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateWorker(UpdateWorkerRequest? updateWorkerRequest)
	{
		_logger.LogInformation("Call method UpdateWorker. Parameters: {updateWorkerRequest}", updateWorkerRequest);
		return (await _adapter.UpdateWorkerAsync(updateWorkerRequest)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> LoginWorker(LoginWorkerRequest? loginWorkerRequest)
	{
		_logger.LogInformation("Call method LoginWorker. Parameters: {loginWorkerRequest}", loginWorkerRequest);
		return (await _adapter.LoginWorkerAsync(loginWorkerRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetWorkerById(int id)
	{
		_logger.LogInformation("Call method GetWorkerById. Parameters: {id}", id);
		return (await _adapter.GetWorkerByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteWorker(int id)
	{
		_logger.LogInformation("Call method DeleteWorker. Parameters: {id}", id);
		return (await _adapter.DeleteWorkerAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{login}")]
	public async Task<IActionResult> GetWorkerByLogin(string login)
	{
		_logger.LogInformation("Call method GetWorkerByLogin. Parameters: {login}", login);
		return (await _adapter.GetWorkerByLoginAsync(login)).GetResponse(Request, Response);
	}

	[HttpGet("{email}")]
	public async Task<IActionResult> GetWorkerByEmail(string email)
	{
		_logger.LogInformation("Call method GetWorkerByEmail. Parameters: {email}", email);
		return (await _adapter.GetWorkerByEmailAsync(email)).GetResponse(Request, Response);
	}
}