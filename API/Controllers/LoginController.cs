using API.Auth;
using API.RequestModels;
using API.ResponseModels;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.StorekeeperDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("/api")]
[ApiController]
public class AuthController(IWorkerContract worker, IStorekeeperContract storekeeper, ILogger<AuthController> logger) : ControllerBase
{
    private readonly IWorkerContract _worker = worker;
    private readonly IStorekeeperContract _storekeeper = storekeeper;
    private readonly ILogger<AuthController> _logger = logger;

    [Route("/login/[action]")]
    [HttpPost]
    public async Task<IActionResult> Worker(UserLoginRequest loginRequest)
    {
        try
        {
            _logger.LogInformation("Call method Worker. Parameters: {loginRequest}", loginRequest);

            var user = await _worker.LoginAsync(loginRequest.Login, loginRequest.Password);

            var tokenString = TokenHendler.GenerateToken(user.Login, user.Id, "worker");

            TokenHendler.SetCookie(Response, tokenString);

            return OperationResponse.OK(tokenString).GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest().GetResponse(Request, Response);
        }
    }

    [Route("/login/[action]")]
    [HttpPost]
    public async Task<IActionResult> Storekeeper(UserLoginRequest loginRequest)
    {
        try
        {
            _logger.LogInformation("Call method Storekeeper. Parameters: {loginRequest}", loginRequest);

            var user = await _storekeeper.LoginAsync(loginRequest.Login, loginRequest.Password);

            var tokenString = TokenHendler.GenerateToken(user.Login, user.Id, "storekeeper");

            TokenHendler.SetCookie(Response, tokenString);

            return OperationResponse.OK(tokenString).GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest().GetResponse(Request, Response);
        }
    }

    [Route("/login/[action]")]
    [HttpPost]
    public async Task Logout()
    {
        try
        {
            Response.Cookies.Delete("access_token");
            Response.StatusCode = 200;
        }
        catch (Exception ex)
        {
            Response.StatusCode = 500;
        }
    }
}

