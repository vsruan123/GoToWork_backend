using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.ProductDTO;

namespace API.AdapterImplementations;

public class ProductAdapter(IProductContract contract, ILogger<ProductAdapter> logger, IMapper mapper) : IProductAdapter
{
    private readonly IProductContract _contract = contract;
    private readonly ILogger<ProductAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<OperationResponse> GetProductsAsync(int? storekeeperId)
    {
        try
        {
            _logger.LogInformation("GetProductsAsync");
            var list = await _contract.GetALLAsync(storekeeperId);
            return OperationResponse.OK(list.Select(_mapper.Map<ProductResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetProductByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetProductByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<ProductResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetProductByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("GetProductByNameAsync");
            var el = await _contract.GetAsync(name: name);
            return OperationResponse.OK(_mapper.Map<ProductResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetProductByNumberAsync(string productNumber)
    {
        try
        {
            _logger.LogInformation("GetProductByNumberAsync");
            var el = await _contract.GetAsync(productNumber: productNumber);
            return OperationResponse.OK(_mapper.Map<ProductResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> LinkProductionToProductAsync(CreateProductionProductRequest? createProductionProductRequest)
    {
        if (createProductionProductRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");
        try
        {
            _logger.LogInformation("LinkProductionToProductAsync");
            await _contract.LinkToProduction(createProductionProductRequest.ProductionId, createProductionProductRequest.ProductId);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateProductAsync(CreateProductRequest? createProductRequest)
    {
        if (createProductRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateProductAsync");
            await _contract.CreateAsync(_mapper.Map<CreateProductDTO>(createProductRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateProductAsync(UpdateProductRequest? updateProductRequest)
    {
        if (updateProductRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateProductAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateProductDTO>(updateProductRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteProductAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteRequirementAsync");
            await _contract.DeleteAsync(id);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }
}
