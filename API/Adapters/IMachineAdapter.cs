using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IMachineAdapter
{
	Task<OperationResponse> GetMachinesAsync(int? storekeeperId, string? status, string? typeMaterial);

	Task<OperationResponse> CreateMachineAsync(CreateMachineRequest? createMachineRequest);

	Task<OperationResponse> UpdateMachineAsync(UpdateMachineRequest? updateMachineRequest);

	Task<OperationResponse> GetMachineByIdAsync(int id);

	Task<OperationResponse> DeleteMachineAsync(int id);

	Task<OperationResponse> GetMachineBySerialNumberAsync(string serialNumber);

	Task<OperationResponse> LinkMachineToProductionAsync(CreateMachineProductionRequest? createMachineProductionRequest);
}