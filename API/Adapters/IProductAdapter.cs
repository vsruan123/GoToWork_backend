using API.RequestModels;
using API.ResponseModels;

namespace API.Adapters;

public interface IProductAdapter
{
	Task<OperationResponse> GetProductsAsync(short? storekeeperId);

	Task<OperationResponse> CreateProductAsync(CreateProductRequest? createProductRequest);

	Task<OperationResponse> UpdateProductAsync(UpdateProductRequest? updateProductRequest);

	Task<OperationResponse> GetProductByIdAsync(short id);

	Task<OperationResponse> DeleteProductAsync(short id);

	Task<OperationResponse> GetProductByNameAsync(string name);

	Task<OperationResponse> GetProductByNumberAsync(string productNumber);
}