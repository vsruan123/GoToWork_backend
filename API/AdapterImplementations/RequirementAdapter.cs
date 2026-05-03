using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.RequirementDTO;

namespace API.AdapterImplementations;

public class RequirementAdapter(IRequirementContract contract, ILogger<RequirementAdapter> logger, IMapper mapper) : IRequirementAdapter
{
    private readonly IRequirementContract _contract = contract;
    private readonly ILogger<RequirementAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<OperationResponse> GetRequirementsAsync(int? storekeeperId, int? productId, string? typeExecution, DateTime? startDateAccept, DateTime? endDateAccept)
    {
        try
        {
            _logger.LogInformation("GetRequirementsAsync");
            var list = await _contract.GetALLAsync(storekeeperId, productId, typeExecution, startDateAccept, endDateAccept);
            return OperationResponse.OK(list.Select(_mapper.Map<RequirementResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetRequirementByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetRequirementByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<RequirementResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetRequirementByTitleAsync(string title)
    {
        try
        {
            _logger.LogInformation("GetRequirementByTitleAsync");
            var el = await _contract.GetAsync(title: title);
            return OperationResponse.OK(_mapper.Map<RequirementResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateRequirementAsync(CreateRequirementRequest? createRequirementRequest)
    {
        if (createRequirementRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateRequirementAsync");
            await _contract.CreateAsync(_mapper.Map<CreateRequirementDTO>(createRequirementRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateRequirementAsync(UpdateRequirementRequest? updateRequirementRequest)
    {
        if (updateRequirementRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateRequirementAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateRequirementDTO>(updateRequirementRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteRequirementAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteRequirementAsync");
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
