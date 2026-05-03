using BusinessLogic.Contarct;
using BusinessLogic.ContractImplementations.StorekeeperLogic;
using BusinessLogic.DTO.WorkpieceDTO;
using Microsoft.Extensions.Logging;
using Model.Enum;
using Model.Validators.Worker;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.Exceptions;

namespace BusinessLogic.ContractImplementations.WorkerLogic;

public class WorkpieceContract(IWorkpieceRepository repository, ILogger<MachineContract> logger) : IWorkpieceContract
{
    private readonly IWorkpieceRepository _repository = repository;
    private readonly ILogger<MachineContract> _logger = logger;


    public async Task<List<ResponseWorkpieceDTO>> GetALLAsync(int? workerId = null, string? material = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(workerId, string.IsNullOrEmpty(material) ? null : (int)Enum.Parse<MachineStatus>(material)))
            .Select(x => new ResponseWorkpieceDTO(x))];
    }

    public async Task<ResponseWorkpieceDTO> GetAsync(int? id = null, string? name = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(name))
        {
            var el = await _repository.GetAsync(id, name) ?? throw new ElementNotFoundException<RepositoryWorkpieceDTO>();
            return new ResponseWorkpieceDTO(el);
        }
        throw new NoNessesaryParameterException();
    }

    public async Task CreateAsync(CreateWorkpieceDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryWorkpieceDTO>();

        var validation = dto.ConvertToWorkpiece();
        WorkpieceValidator validator = new WorkpieceValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryWorkpieceDTO>(result.Errors[0].ToString());

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null)
            throw new ElementAlreadyExistsException<RepositoryWorkpieceDTO>();

        await _repository.CreateAsync(new RepositoryWorkpieceDTO(validation));
    }

    public async Task UpdateAsync(UpdateWorkpieceDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryWorkpieceDTO>();

        var validation = dto.ConvertToWorkpiece();
        WorkpieceValidator validator = new WorkpieceValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryWorkpieceDTO>(result.Errors[0].ToString());

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryWorkpieceDTO>();

        var checkName = await _repository.GetAsync(name: dto.Name);
        if (checkName is not null && checkName.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryWorkpieceDTO>();

        await _repository.UpdateAsync(new RepositoryWorkpieceDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryWorkpieceDTO>();

        await _repository.DeleteAsync(id);
    }
}
