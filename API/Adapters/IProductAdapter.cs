using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IProductAdapter
{
	Task<OperationResponse> GetProductsAsync(int? storekeeperId);

	Task<OperationResponse> CreateProductAsync(CreateProductRequest? createProductRequest);

	Task<OperationResponse> UpdateProductAsync(UpdateProductRequest? updateProductRequest);

	Task<OperationResponse> GetProductByIdAsync(int id);

	Task<OperationResponse> DeleteProductAsync(int id);

	Task<OperationResponse> GetProductByNameAsync(string name);

	Task<OperationResponse> GetProductByNumberAsync(string productNumber);
    Task<OperationResponse> LinkProductionToProductAsync(CreateProductionProductRequest? createProductionProductRequest);

}