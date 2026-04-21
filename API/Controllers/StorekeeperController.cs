using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Adapters;
using API.RequestModels;

namespace API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
//[Authorize]
public class StorekeeperController(IStorekeeperAdapter adapter, ILogger<StorekeeperController> logger) : ControllerBase
{
	private readonly IStorekeeperAdapter _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));

	private readonly ILogger<StorekeeperController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

	[HttpGet]
	public async Task<IActionResult> GetStorekeepers(string? isDelete)
	{
		_logger.LogInformation("Call method GetStorekeepers. Parameters: {isDelete}", isDelete);
		return (await _adapter.GetStorekeepersAsync(isDelete)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> CreateStorekeeper(CreateStorekeeperRequest? createStorekeeperRequest)
	{
		_logger.LogInformation("Call method CreateStorekeeper. Parameters: {createStorekeeperRequest}", createStorekeeperRequest);
		return (await _adapter.CreateStorekeeperAsync(createStorekeeperRequest)).GetResponse(Request, Response);
	}

	[HttpPut]
	public async Task<IActionResult> UpdateStorekeeper(UpdateStorekeeperRequest? updateStorekeeperRequest)
	{
		_logger.LogInformation("Call method UpdateStorekeeper. Parameters: {updateStorekeeperRequest}", updateStorekeeperRequest);
		return (await _adapter.UpdateStorekeeperAsync(updateStorekeeperRequest)).GetResponse(Request, Response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetStorekeeperById(int id)
	{
		_logger.LogInformation("Call method GetStorekeeperById. Parameters: {id}", id);
		return (await _adapter.GetStorekeeperByIdAsync(id)).GetResponse(Request, Response);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteStorekeeper(int id)
	{
		_logger.LogInformation("Call method DeleteStorekeeper. Parameters: {id}", id);
		return (await _adapter.DeleteStorekeeperAsync(id)).GetResponse(Request, Response);
	}

	[HttpGet("{login}")]
	public async Task<IActionResult> GetStorekeeperByLogin(string login)
	{
		_logger.LogInformation("Call method GetStorekeeperByLogin. Parameters: {login}", login);
		return (await _adapter.GetStorekeeperByLoginAsync(login)).GetResponse(Request, Response);
	}

	[HttpGet("{email}")]
	public async Task<IActionResult> GetStorekeeperByEmail(string email)
	{
		_logger.LogInformation("Call method GetStorekeeperByEmail. Parameters: {email}", email);
		return (await _adapter.GetStorekeeperByEmailAsync(email)).GetResponse(Request, Response);
	}

	[HttpPost]
	public async Task<IActionResult> LoginStorekeeper(LoginStorekeeperRequest? loginStorekeeperRequest)
	{
		_logger.LogInformation("Call method LoginStorekeeper. Parameters: {loginStorekeeperRequest}", loginStorekeeperRequest);
		return (await _adapter.LoginStorekeeperAsync(loginStorekeeperRequest)).GetResponse(Request, Response);
	}
}