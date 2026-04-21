using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IWorkerAdapter
{
	Task<OperationResponse> GetWorkersAsync(string? isDelete);

	Task<OperationResponse> CreateWorkerAsync(CreateWorkerRequest? createWorkerRequest);

	Task<OperationResponse> UpdateWorkerAsync(UpdateWorkerRequest? updateWorkerRequest);

	Task<OperationResponse> LoginWorkerAsync(LoginWorkerRequest? loginWorkerRequest);

	Task<OperationResponse> GetWorkerByIdAsync(int id);

	Task<OperationResponse> DeleteWorkerAsync(int id);

	Task<OperationResponse> GetWorkerByLoginAsync(string login);

	Task<OperationResponse> GetWorkerByEmailAsync(string email);
}