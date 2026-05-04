using BusinessLogic.Contarct;
using BusinessLogic.DTO.ProductDTO;
using BusinessLogic.DTO.ProductionProductDTO;
using BusinessLogic.Exceptions;
using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.Repositories.Worker;
using Microsoft.Extensions.Logging;
using Model.Validators.Storekeeper;

namespace BusinessLogic.ContractImplementations.StorekeeperLogic;

public class ProductContract(IProductRepository repository, IProductionProductRepository productRepository, ILogger<ProductContract> logger) : IProductContract
{
    private readonly IProductRepository _repository = repository;
    private readonly IProductionProductRepository _productRepository = productRepository;
    private readonly ILogger<ProductContract> _logger = logger;

    public async Task<List<ResponseProductDTO>> GetALLAsync(int? storekeeperId = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(storekeeperId)).Select(x => new ResponseProductDTO(x))];
    }

    public async Task<ResponseProductDTO> GetAsync(int? id = null, string? name = null, string? productNumber = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(productNumber))
        {
            var el = await _repository.GetAsync(id, name, productNumber) ?? throw new ElementNotFoundException<RepositoryProductDTO>();
            return new ResponseProductDTO(el);
        }
        throw new NoNessesaryParameterException();
    }

    public async Task LinkToProduction(int productionId, int productId)
    {
        _logger.LogInformation("Call Method LinkToProduct");
        var checkProductId = _repository.GetAsync(productId);
        if (checkProductId is null)
            throw new ElementNotFoundException<RepositoryProductionProductDTO>();
        await _productRepository.LinkProductionToProduct(productionId, productId);
    }

    public async Task CreateAsync(CreateProductDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryProductDTO>();

        var validation = dto.ConvertToProduct();
        ProductValidator validator = new ProductValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryProductDTO>(result.Errors[0].ToString());

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null)
            throw new ElementAlreadyExistsException<RepositoryProductDTO>();

        var checkProductNumber = await _repository.GetAsync(productNumber: dto.ProductNumber);
        if (checkProductNumber is not null)
            throw new ElementAlreadyExistsException<RepositoryProductDTO>();

        await _repository.CreateAsync(new RepositoryProductDTO(validation));
    }

    public async Task UpdateAsync(UpdateProductDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryProductDTO>();

        var validation = dto.ConvertToProduct();
        ProductValidator validator = new ProductValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryProductDTO>(result.Errors[0].ToString());

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryProductDTO>();

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null && checkName.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryProductDTO>();

        var checkProductNumber = await _repository.GetAsync(productNumber: dto.ProductNumber);
        if (checkProductNumber is not null && checkProductNumber.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryProductDTO>();

        await _repository.UpdateAsync(new RepositoryProductDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryProductDTO>();

        await _repository.DeleteAsync(id);
    }
}
