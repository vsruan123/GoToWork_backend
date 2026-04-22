using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.StepExecutionDTO;

namespace API.AdapterImplementations;

public class StepExecutionAdapter(IStepExecutionContract contract, ILogger<StepExecutionAdapter> logger, IMapper mapper) : IStepExecutionAdapter
{
    private readonly IStepExecutionContract _contract = contract;
    private readonly ILogger<StepExecutionAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<OperationResponse> GetStepExecutionsAsync(int? workerId)
    {
        try
        {
            _logger.LogInformation("GetStepExecutionsAsync");
            var list = await _contract.GetALLAsync(workerId);
            return OperationResponse.OK(list.Select(_mapper.Map<StepExecutionResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetStepExecutionByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetStepExecutionByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<StepExecutionResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetStepExecutionByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("GetStepExecutionByTitleAsync");
            var el = await _contract.GetAsync(name: name);
            return OperationResponse.OK(_mapper.Map<StepExecutionResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateStepExecutionAsync(CreateStepExecutionRequest? createStepExecutionRequest)
    {
        if (createStepExecutionRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateStepExecutionAsync");
            await _contract.CreateAsync(_mapper.Map<CreateStepExecutionDTO>(createStepExecutionRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateStepExecutionAsync(UpdateStepExecutionRequest? updateStepExecutionRequest)
    {
        if (updateStepExecutionRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateStepExecutionAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateStepExecutionDTO>(updateStepExecutionRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteStepExecutionAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteStepExecutionAsync");
            await _contract.DeleteAsync(id);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }
}
