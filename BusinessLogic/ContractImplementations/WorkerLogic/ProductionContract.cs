using BusinessLogic.Contarct;
using BusinessLogic.DTO.ProductionDTO;
using Microsoft.Extensions.Logging;
using Model.Validators.Worker;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.Exceptions;

namespace BusinessLogic.ContractImplementations.WorkerLogic;

public class ProductionContract(IProductionRepository repository, ILogger<ProductionContract> logger) : IProductionContract
{
    private readonly IProductionRepository _repository = repository;
    private readonly ILogger<ProductionContract> _logger = logger;


    public async Task<List<ResponseProductionDTO>> GetALLAsync(int? workerId = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(workerId))
            .Select(x => new ResponseProductionDTO(x))];
    }

    public async Task<ResponseProductionDTO> GetAsync(int? id = null, string? productionNumber = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(productionNumber))
        {
            var el = await _repository.GetAsync(id, productionNumber) ?? throw new ElementNotFoundException<RepositoryProductionDTO>();
            return new ResponseProductionDTO(el);
        }
        throw new NoNessesaryParameterException();
    }

    public Task LinkToProduct(int productionId, int productId)
    {
        //доделать
        throw new NotImplementedException();
    }

    public async Task CreateAsync(CreateProductionDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryProductionDTO>();

        var validation = dto.ConvertToProduction();
        ProductionValidator validator = new ProductionValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryProductionDTO>(result.Errors[0].ToString());

        var checkProductionNumber = await _repository.GetAsync(productionNumber: dto.ProductionNumber);
        if (checkProductionNumber is not null)
            throw new ElementAlreadyExistsException<RepositoryProductionDTO>();

        await _repository.CreateAsync(new RepositoryProductionDTO(validation));
    }

    public async Task UpdateAsync(UpdateProductionDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryProductionDTO>();

        var validation = dto.ConvertToProduction();
        ProductionValidator validator = new ProductionValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryProductionDTO>(result.Errors[0].ToString());

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryProductionDTO>();

        var checkProductionNumber = await _repository.GetAsync(productionNumber: dto.ProductionNumber);
        if (checkProductionNumber is not null && checkProductionNumber.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryProductionDTO>();

        await _repository.UpdateAsync(new RepositoryProductionDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryProductionDTO>();

        await _repository.DeleteAsync(id);
    }
}
