using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IStepExecutionAdapter
{
	Task<OperationResponse> GetStepExecutionsAsync(int? workerId);

	Task<OperationResponse> CreateStepExecutionAsync(CreateStepExecutionRequest? createStepExecutionRequest);

	Task<OperationResponse> UpdateStepExecutionAsync(UpdateStepExecutionRequest? updateStepExecutionRequest);

	Task<OperationResponse> GetStepExecutionByIdAsync(int id);

	Task<OperationResponse> DeleteStepExecutionAsync(int id);

	Task<OperationResponse> GetStepExecutionByNameAsync(string name);
}