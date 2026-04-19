using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using BusinessLogic.Contarct;

namespace API.AdapterImplementations;

public class RequirementAdapter(IRequirementContarct contract, ILogger<RequirementAdapter> logger) : IRequirementAdapter
{
    private readonly IRequirementContarct _contract = contract;
    private readonly ILogger<RequirementAdapter> _logger = logger;

    public async Task<OperationResponse> CreateRequirementAsync(CreateRequirementRequest? createRequirementRequest)
    {
        if (createRequirementRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateRequirementAsync");
            return OperationResponse.OK("asd");
        }
        catch (Exception ex)
        {
            return OperationResponse.OK("asd");
        }
    }

    public Task<OperationResponse> DeleteRequirementAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetRequirementByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetRequirementByTitleAsync(string title)
    {
        throw new NotImplementedException();
    }

    public async Task<OperationResponse> GetRequirementsAsync(int? storekeeperId, int? productId, string? typeExecution, DateTime? startDateAccept, DateTime? endDateAccept)
    {
        var list = await _contract.GetALLAsync(storekeeperId, productId, typeExecution, startDateAccept, endDateAccept);
        var response = list.Select(x => new RequirementResponse
        {
            Id = x.Id,
            Title = x.Title,
            Description = x.Description,
            ProductId = x.ProductId,
            TypeExecution = x.TypeExecution,
            StorekeeperId = x.StorekeeperId
        });
        return OperationResponse.OK(response);
    }

    public Task<OperationResponse> UpdateRequirementAsync(UpdateRequirementRequest? updateRequirementRequest)
    {
        throw new NotImplementedException();
    }
}
