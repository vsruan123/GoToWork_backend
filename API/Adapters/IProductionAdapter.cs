using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IProductionAdapter
{
	Task<OperationResponse> GetProductionsAsync(int? workerId);

	Task<OperationResponse> CreateProductionAsync(CreateProductionRequest? createProductionRequest);

	Task<OperationResponse> UpdateProductionAsync(UpdateProductionRequest? updateProductionRequest);

	Task<OperationResponse> GetProductionByIdAsync(int id);

	Task<OperationResponse> DeleteProductionAsync(int id);

	Task<OperationResponse> GetProductionByNumberAsync(string productionNumber);

	Task<OperationResponse> LinkProductionToProductAsync(CreateProductionProductRequest? createProductionProductRequest);
}