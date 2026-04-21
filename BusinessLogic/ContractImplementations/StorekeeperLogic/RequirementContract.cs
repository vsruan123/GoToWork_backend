using BusinessLogic.Contarct;
using BusinessLogic.DTO.RequirementDTO;
using Microsoft.Extensions.Logging;
using Model.Enum;
using Model.Validators.Storekeeper;
using BusinessLogic.Repositories.Storekeeper;

namespace BusinessLogic.ContractImplementations.StorekeeperLogic;

public class RequirementContract(IRequirementRepository repository, ILogger<RequirementContract> logger) : IRequirementContract
{
    private readonly IRequirementRepository _repository = repository;
    private readonly ILogger<RequirementContract> _logger = logger;

    public async Task<List<ResponseRequirementDTO>> GetALLAsync(
        int? storekeeperId = null,
        int? productId = null,
        string? typeExecution = null,
        DateTime? startDateAccept = null,
        DateTime? endDateAccept = null)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(storekeeperId,
            productId,
            string.IsNullOrEmpty(typeExecution) ? null : (int)Enum.Parse<TypeExecution>(typeExecution),
            startDateAccept,
            endDateAccept))
            .Select(x => new ResponseRequirementDTO(x))];
    }

    public async Task<ResponseRequirementDTO> GetAsync(int? id = null, string? title = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(title))
        {
            var el = await _repository.GetAsync(id, title) ?? throw new NotImplementedException(); // ?? ENF ;
            return new ResponseRequirementDTO(el);
        }
        throw new NotImplementedException(); //throw NNP; 
    }

    public async Task CreateAsync(CreateRequirementDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToRequirement();
        RequirementValidator validator = new RequirementValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new NotImplementedException(); //throw ENV; 

        var checkTitle = await _repository.GetAsync(title: dto.Title);
        if (checkTitle is not null)
            throw new NotImplementedException(); //throw EAE; 

        await _repository.CreateAsync(new RepositoryRequirementDTO(validation));
    }

    public async Task UpdateAsync(UpdateRequirementDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToRequirement();
        RequirementValidator validator = new RequirementValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new NotImplementedException(); //throw ENV; 

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new NotImplementedException(); //throw ENF; 

        var checkTitle = await _repository.GetAsync(title: dto.Title);
        if (checkTitle is not null && checkTitle.Id != dto.Id)
            throw new NotImplementedException(); //throw EAE; 

        await _repository.UpdateAsync(new RepositoryRequirementDTO(validation));
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new NotImplementedException(); //throw ENF; 

        await _repository.DeleteAsync(id);
    }
}
