using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IWorkpieceAdapter
{
	Task<OperationResponse> GetWorkpiecesAsync(int? workerId, string? material);

	Task<OperationResponse> CreateWorkpieceAsync(CreateWorkpieceRequest? createWorkpieceRequest);

	Task<OperationResponse> UpdateWorkpieceAsync(UpdateWorkpieceRequest? updateWorkpieceRequest);

	Task<OperationResponse> GetWorkpieceByIdAsync(int id);

	Task<OperationResponse> DeleteWorkpieceAsync(int id);

	Task<OperationResponse> GetWorkpieceByNameAsync(string name);
}