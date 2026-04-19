using API.Adapters;
using API.RequestModels;
using API.ResponseModels;

namespace API.AdapterImplementations;

public class ProductAdapter : IProductAdapter
{
    public Task<OperationResponse> CreateProductAsync(CreateProductRequest? createProductRequest)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> DeleteProductAsync(short id)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetProductByIdAsync(short id)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetProductByNameAsync(string name)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetProductByNumberAsync(string productNumber)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> GetProductsAsync(short? storekeeperId)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResponse> UpdateProductAsync(UpdateProductRequest? updateProductRequest)
    {
        throw new NotImplementedException();
    }
}
