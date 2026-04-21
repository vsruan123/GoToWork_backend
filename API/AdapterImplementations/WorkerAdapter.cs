using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.WorkerDTO;

namespace API.AdapterImplementations;

public class WorkerAdapter(IWorkerContract contract, ILogger<WorkerAdapter> logger, IMapper mapper) : IWorkerAdapter
{
    private readonly IWorkerContract _contract = contract;
    private readonly ILogger<WorkerAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;


    public async Task<OperationResponse> GetWorkersAsync(string? isDelete)
    {
        try
        {
            _logger.LogInformation("GetWorkersAsync");
            var list = await _contract.GetALLAsync(bool.Parse(isDelete ?? "false"));
            return OperationResponse.OK(list.Select(_mapper.Map<WorkerResponse>));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetWorkerByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetWorkerByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<WorkerResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetWorkerByLoginAsync(string login)
    {
        try
        {
            _logger.LogInformation("GetWorkerByLoginAsync");
            var el = await _contract.GetAsync(login: login);
            return OperationResponse.OK(_mapper.Map<WorkerResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetWorkerByEmailAsync(string email)
    {
        try
        {
            _logger.LogInformation("GetWorkerByEmailAsync");
            var el = await _contract.GetAsync(email: email);
            return OperationResponse.OK(_mapper.Map<WorkerResponse>(el));
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> LoginWorkerAsync(LoginWorkerRequest? loginWorkerRequest)
    {
        if (loginWorkerRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("LoginAsync");
            var result = await _contract.LoginAsync(loginWorkerRequest.Login, loginWorkerRequest.Password);
            return OperationResponse.OK(result);
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateWorkerAsync(CreateWorkerRequest? createWorkerRequest)
    {
        if (createWorkerRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateWorkerAsync");
            await _contract.CreateAsync(_mapper.Map<CreateWorkerDTO>(createWorkerRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateWorkerAsync(UpdateWorkerRequest? updateWorkerRequest)
    {
        if (updateWorkerRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");
        try
        {
            _logger.LogInformation("UpdateWorkerAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateWorkerDTO>(updateWorkerRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteWorkerAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteWorkerAsync");
            await _contract.DeleteAsync(id);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            return OperationResponse.BadRequest(ex.Message);
        }
    }
}
