using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IRequirementAdapter
{
	Task<OperationResponse> GetRequirementsAsync(int? storekeeperId, int? productId, string? typeExecution, DateTime? startDateAccept, DateTime? endDateAccept);

	Task<OperationResponse> CreateRequirementAsync(CreateRequirementRequest? createRequirementRequest);

	Task<OperationResponse> GetRequirementByIdAsync(int id);

	Task<OperationResponse> UpdateRequirementAsync(UpdateRequirementRequest? updateRequirementRequest);

	Task<OperationResponse> DeleteRequirementAsync(int id);

	Task<OperationResponse> GetRequirementByTitleAsync(string title);
}