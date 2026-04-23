using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.ProductionDTO;

namespace API.AdapterImplementations;

public class ProductionAdapter(IProductionContract contract, ILogger<ProductionAdapter> logger, IMapper mapper) : IProductionAdapter
{
    private readonly IProductionContract _contract = contract;
    private readonly ILogger<ProductionAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<OperationResponse> GetProductionsAsync(int? workerId)
    {
        try
        {
            _logger.LogInformation("GetProductionsAsync");
            var list = await _contract.GetALLAsync(workerId);
            return OperationResponse.OK(list.Select(_mapper.Map<ProductionResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetProductionByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetProductionByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<ProductionResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetProductionByNumberAsync(string productionNumber)
    {
        try
        {
            _logger.LogInformation("GetProductionByTitleAsync");
            var el = await _contract.GetAsync(productionNumber: productionNumber);
            return OperationResponse.OK(_mapper.Map<ProductionResponse>(el));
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
            await _contract.LinkToProduct(createProductionProductRequest.ProductionId, createProductionProductRequest.ProductId);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateProductionAsync(CreateProductionRequest? createProductionRequest)
    {
        if (createProductionRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateProductionAsync");
            await _contract.CreateAsync(_mapper.Map<CreateProductionDTO>(createProductionRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateProductionAsync(UpdateProductionRequest? updateProductionRequest)
    {
        if (updateProductionRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateProductionAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateProductionDTO>(updateProductionRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteProductionAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteProductionAsync");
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
