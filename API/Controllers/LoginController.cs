using API.Auth;
using API.RequestModels;
using API.ResponseModels;
using BusinessLogic.Contarct;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
[Route("/api")]
public class AuthController(IWorkerContract worker, IStorekeeperContract storekeeper, ILogger<AuthController> logger) : ControllerBase
{
    private readonly IWorkerContract _worker = worker;
    private readonly IStorekeeperContract _storekeeper = storekeeper;
    private readonly ILogger<AuthController> _logger = logger;

    [Route("login/[action]")]
    [HttpPost]
    public async Task<IActionResult> Worker(UserLoginRequest? loginRequest)
    {
        if (loginRequest is null)
            return BadRequest();

        try
        {
            _logger.LogInformation("Call method Worker. Parameters: {loginRequest}", loginRequest);
            if (string.IsNullOrEmpty(loginRequest.Password) || string.IsNullOrEmpty(loginRequest.Login))
                return BadRequest();
            var user = await _worker.LoginAsync(loginRequest.Login, loginRequest.Password);
            var tokenString = TokenHendler.GenerateToken(user.Id, user.Login, user.Email, user.FIO, "worker");
            var response = new LoginResponse
            {
                Id = user.Id,
                Login = user.Login,
                FIO = user.FIO,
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

    [Route("login/[action]")]
    [HttpPost]
    public async Task<IActionResult> Storekeeper(UserLoginRequest? loginRequest)
    {
        if (loginRequest is null)
            return BadRequest();

        try
        {
            _logger.LogInformation("Call method Storekeeper. Parameters: {loginRequest}", loginRequest);
            if (string.IsNullOrEmpty(loginRequest.Password) || string.IsNullOrEmpty(loginRequest.Login))
                return BadRequest();
            var user = await _storekeeper.LoginAsync(loginRequest.Login, loginRequest.Password);
            var tokenString = TokenHendler.GenerateToken(user.Id, user.Login, user.Email, user.FIO, "storekeeper");
            var response = new LoginResponse
            {
                Id = user.Id,
                Login = user.Login,
                FIO = user.FIO,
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

    [Route("logout")]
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

    [Route("checkAuth")]
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CheckAuth()
    {
        try
        {
            string tokenString = string.Empty;
            if (Request.Cookies.TryGetValue("access_token", out tokenString) && User is not null)
            {
                var response = new LoginResponse
                {
                    Id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                    Login = User.FindFirst(ClaimTypes.Name).Value,
                    FIO = User.FindFirst(ClaimTypes.GivenName).Value,
                    Email = User.FindFirst(ClaimTypes.Email).Value,
                    Token = tokenString,
                };
                return OperationResponse.OK(response).GetResponse(Request, Response);
            }
            return OperationResponse.BadRequest().GetResponse(Request, Response);
        }
        catch (Exception ex)
        {
            return OperationResponse.InternalServerError().GetResponse(Request, Response);
        }
    }
}

