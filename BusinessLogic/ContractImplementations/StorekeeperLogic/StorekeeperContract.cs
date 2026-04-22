using BusinessLogic.Contarct;
using BusinessLogic.DTO.StorekeeperDTO;
using Microsoft.Extensions.Logging;
using Model.Validators.Storekeeper;
using BusinessLogic.Repositories.Storekeeper;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogic.ContractImplementations.StorekeeperLogic;

public class StorekeeperContract(
    IStorekeeperRepository repository,
    ILogger<StorekeeperContract> logger,
    IPasswordHasher<RepositoryStorekeeperDTO> passwordHasher
    ) : IStorekeeperContract
{
    private readonly IStorekeeperRepository _repository = repository;
    private readonly ILogger<StorekeeperContract> _logger = logger;
    private readonly IPasswordHasher<RepositoryStorekeeperDTO> _passwordHasher = passwordHasher;

    public async Task<List<ResponseStorekeeperDTO>> GetALLAsync(bool isDelete = false)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(isDelete))
            .Select(x => new ResponseStorekeeperDTO(x))];
    }

    public async Task<ResponseStorekeeperDTO> GetAsync(int? id = null, string? login = null, string? email = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(login) || !string.IsNullOrEmpty(email))
        {
            var el = await _repository.GetAsync(id, login, email) ?? throw new NotImplementedException(); // ?? ENF ;
            return new ResponseStorekeeperDTO(el);
        }
        throw new NotImplementedException(); //throw NNP; 
    }

    public async Task CreateAsync(CreateStorekeeperDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToStorekeeper();
        StorekeeperValidator validator = new StorekeeperValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new NotImplementedException(); //throw ENV; 

        var checkLogin = await _repository.GetAsync(login: dto.Login);
        if (checkLogin is not null)
            throw new NotImplementedException(); //throw EAE; 

        var checkEmail = await _repository.GetAsync(email: dto.Email);
        if (checkEmail is not null)
            throw new NotImplementedException(); //throw EAE;

        var element = new RepositoryStorekeeperDTO(validation);
        element.Password = _passwordHasher.HashPassword(element, element.Password);

        await _repository.CreateAsync(element);
    }

    public async Task<ResponseStorekeeperDTO> LoginAsync(string login, string pass)
    {
        _logger.LogInformation("Call Method LoginAsync");
        var loginCheck = await _repository.GetAsync(login: login);
        if (loginCheck is null)
            throw new NotImplementedException(); // throw ENF;
        var result = _passwordHasher.VerifyHashedPassword(loginCheck, loginCheck.Password, pass);
        if (result == PasswordVerificationResult.Success)
            return new ResponseStorekeeperDTO(loginCheck);
        throw new NotImplementedException(); // throw WP;
    }

    public async Task UpdateAsync(UpdateStorekeeperDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToStorekeeper();
        StorekeeperValidator validator = new StorekeeperValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new NotImplementedException(); //throw ENV; 

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new NotImplementedException(); //throw ENF; 

        var checkLogin = await _repository.GetAsync(login: dto.Login);
        if (checkLogin is not null && checkLogin.Id != dto.Id)
            throw new NotImplementedException(); //throw EAE; 

        var checkEmail = await _repository.GetAsync(email: dto.Email);
        if (checkEmail is not null && checkEmail.Id != dto.Id)
            throw new NotImplementedException(); //throw EAE;

        var element = new RepositoryStorekeeperDTO(validation);
        element.Password = _passwordHasher.HashPassword(element, element.Password);

        await _repository.UpdateAsync(element);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new NotImplementedException(); //throw ENF; 
        
        if (checkId.IsDelete)
            throw new NotImplementedException(); //throw EAD;

        await _repository.DeleteAsync(id);
    }
}
