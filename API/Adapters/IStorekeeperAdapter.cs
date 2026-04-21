using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IStorekeeperAdapter
{
	Task<OperationResponse> GetStorekeepersAsync(string? isDelete);

	Task<OperationResponse> CreateStorekeeperAsync(CreateStorekeeperRequest? createStorekeeperRequest);

	Task<OperationResponse> UpdateStorekeeperAsync(UpdateStorekeeperRequest? updateStorekeeperRequest);

	Task<OperationResponse> GetStorekeeperByIdAsync(int id);

	Task<OperationResponse> DeleteStorekeeperAsync(int id);

	Task<OperationResponse> GetStorekeeperByLoginAsync(string login);

	Task<OperationResponse> GetStorekeeperByEmailAsync(string email);

	Task<OperationResponse> LoginStorekeeperAsync(LoginStorekeeperRequest? loginStorekeeperRequest);
}