using BusinessLogic.Contarct;
using BusinessLogic.DTO.StepExecutionDTO;
using Microsoft.Extensions.Logging;
using Model.Validators.Worker;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.Exceptions;

namespace BusinessLogic.ContractImplementations.WorkerLogic;

public class StepExecutionContract(IStepExecutionRepository repository, ILogger<StepExecutionContract> logger) : IStepExecutionContract
{
    private readonly IStepExecutionRepository _repository = repository;
    private readonly ILogger<StepExecutionContract> _logger = logger;


    public async Task<List<ResponseStepExecutionDTO>> GetALLAsync(int? workerId = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(workerId))
            .Select(x => new ResponseStepExecutionDTO(x))];
    }

    public async Task<ResponseStepExecutionDTO> GetAsync(int? id = null, string? name = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(name))
        {
            var el = await _repository.GetAsync(id, name) ?? throw new ElementNotFoundException<RepositoryStepExecutionDTO>();
            return new ResponseStepExecutionDTO(el);
        }
        throw new NoNessesaryParameterException(); 
    }

    public async Task CreateAsync(CreateStepExecutionDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryStepExecutionDTO>();

        var validation = dto.ConvertToStepExecution();
        StepExecutionValidator validator = new StepExecutionValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryStepExecutionDTO>(result.Errors[0].ToString());

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null)
            throw new ElementAlreadyExistsException<RepositoryStepExecutionDTO>();

        await _repository.CreateAsync(new RepositoryStepExecutionDTO(validation));
    }

    public async Task UpdateAsync(UpdateStepExecutionDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryStepExecutionDTO>();

        var validation = dto.ConvertToStepExecution();
        StepExecutionValidator validator = new StepExecutionValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryStepExecutionDTO>(result.Errors[0].ToString());

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryStepExecutionDTO>();

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null && checkName.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryStepExecutionDTO>();

        await _repository.UpdateAsync(new RepositoryStepExecutionDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryStepExecutionDTO>();

        await _repository.DeleteAsync(id);
    }
}
