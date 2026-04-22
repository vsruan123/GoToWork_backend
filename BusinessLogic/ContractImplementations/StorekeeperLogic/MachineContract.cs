using BusinessLogic.Contarct;
using BusinessLogic.DTO.MachineDTO;
using Microsoft.Extensions.Logging;
using Model.Enum;
using Model.Validators.Storekeeper;
using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.DTO.MachineProductionDTO;
using BusinessLogic.Exceprions;
using BusinessLogic.DTO.ProductionDTO;

namespace BusinessLogic.ContractImplementations.StorekeeperLogic;

public class MachineContract(IMachineRepository repository, IProductionContract productionContract, ILogger<MachineContract> logger) : IMachineContract
{
    private readonly IMachineRepository _repository = repository;
    private readonly IProductionContract _productionContract = productionContract;
    private readonly ILogger<MachineContract> _logger = logger;

    public async Task<List<ResponseMachineDTO>> GetALLAsync(int? storekeeperId = null, string? status = null, string? typeMaterial = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(storekeeperId,
            string.IsNullOrEmpty(status) ? null : (int)Enum.Parse<MachineStatus>(status),
            string.IsNullOrEmpty(typeMaterial) ? null : (int)Enum.Parse<MaterialType>(typeMaterial)))
            .Select(x => new ResponseMachineDTO(x))];
    }

    public async Task<ResponseMachineDTO> GetAsync(int? id = null, string? serialNumber = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(serialNumber))
        {
            var el = await _repository.GetAsync(id, serialNumber) ?? throw new ElementNotFoundException<RepositoryMachineDTO>();
            return new ResponseMachineDTO(el);
        }
        throw new NoNessesaryParameterException();
    }

    public async Task LinkToProduction(int machineId, int productionId)
    {
        _logger.LogInformation("Call Method LinkToProductions");
        var checkMachine = await _repository.GetAsync(machineId);
        if (checkMachine is null)
            throw new ElementNotFoundException<RepositoryMachineDTO>();
        var checkProduction = await _productionContract.GetAsync(productionId);
        if (checkProduction is null)
            throw new ElementNotFoundException<RepositoryProductionDTO>();

        checkMachine.Productions.Add(new RepositoryMachineProductionDTO() {
            MachineId = machineId,
            ProductionId = productionId,
        });

        await _repository.UpdateAsync(checkMachine);
    }

    public async Task CreateAsync(CreateMachineDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryMachineDTO>();

        var validation = dto.ConvertToMachine();
        MachineValidator validator = new MachineValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryMachineDTO>(result.Errors[0].ErrorMessage);

        var checkName = await _repository.GetAsync(serialNumber: dto.SerialNumber);
        if (checkName is not null)
            throw new ElementAlreadyExistsException<RepositoryMachineDTO>();

        await _repository.CreateAsync(new RepositoryMachineDTO(validation));
    }

    public async Task UpdateAsync(UpdateMachineDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryMachineDTO>();

        var validation = dto.ConvertToMachine();
        MachineValidator validator = new MachineValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryMachineDTO>(result.Errors[0].ErrorMessage);

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryMachineDTO>();

        var checkName = await _repository.GetAsync(serialNumber: dto.SerialNumber);
        if (checkName is not null && checkName.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryMachineDTO>();

        await _repository.UpdateAsync(new RepositoryMachineDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryMachineDTO>();

        await _repository.DeleteAsync(id);
    }
}
