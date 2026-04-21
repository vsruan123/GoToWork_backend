using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.StorekeeperDTO;
using System.Diagnostics.Contracts;

namespace API.AdapterImplementations;

public class StorekeeperAdapter(IStorekeeperContract contract, ILogger<StorekeeperAdapter> logger, IMapper mapper) : IStorekeeperAdapter
{
    private readonly IStorekeeperContract _contract = contract;
    private readonly ILogger<StorekeeperAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;


    public async Task<OperationResponse> GetStorekeepersAsync(string? isDelete)
    {
        try
        {
            _logger.LogInformation("GetStorekeepersAsync");
            var list = await _contract.GetALLAsync(bool.Parse(isDelete ?? "false"));
            return OperationResponse.OK(list.Select(_mapper.Map<StorekeeperResponse>));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetStorekeeperByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetStorekeeperByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<StorekeeperResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetStorekeeperByLoginAsync(string login)
    {
        try
        {
            _logger.LogInformation("GetStorekeeperByLoginAsync");
            var el = await _contract.GetAsync(login: login);
            return OperationResponse.OK(_mapper.Map<StorekeeperResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetStorekeeperByEmailAsync(string email)
    {
        try
        {
            _logger.LogInformation("GetStorekeeperByEmailAsync");
            var el = await _contract.GetAsync(email: email);
            return OperationResponse.OK(_mapper.Map<StorekeeperResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> LoginStorekeeperAsync(LoginStorekeeperRequest? loginStorekeeperRequest)
    {
        if (loginStorekeeperRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("LoginAsync");
            var result = await _contract.LoginAsync(loginStorekeeperRequest.Login, loginStorekeeperRequest.Password);
            return OperationResponse.OK(result);
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateStorekeeperAsync(CreateStorekeeperRequest? createStorekeeperRequest)
    {
        if (createStorekeeperRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateStorekeeperAsync");
            await _contract.CreateAsync(_mapper.Map<CreateStorekeeperDTO>(createStorekeeperRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateStorekeeperAsync(UpdateStorekeeperRequest? updateStorekeeperRequest)
    {
        if (updateStorekeeperRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");
        try
        {
            _logger.LogInformation("UpdateStorekeeperAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateStorekeeperDTO>(updateStorekeeperRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteStorekeeperAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteStorekeeperAsync");
            await _contract.DeleteAsync(id);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }
}
