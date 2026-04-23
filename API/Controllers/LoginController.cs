using API.Auth;
using API.RequestModels;
using API.ResponseModels;
using BusinessLogic.Contarct;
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
            var response = new LoginResponse
            {
                Id = user.Id,
                Login = user.Login,
                Email = user.Email,
                Token = tokenString,
            };
            TokenHendler.SetCookie(Response, tokenString);

            return OperationResponse.OK(response).GetResponse(Request, Response);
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
            var response = new LoginResponse
            {
                Id = user.Id,
                Login = user.Login,
                Email = user.Email,
                Token = tokenString,
            };
            TokenHendler.SetCookie(Response, tokenString);

            return OperationResponse.OK(response).GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest().GetResponse(Request, Response);
        }
    }

    [Route("/[action]")]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        try
        {
            Response.Cookies.Delete("access_token");
            return OperationResponse.NoContent().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            return OperationResponse.InternalServerError().GetResponse(Request, Response);
        }
    }
}

