using BusinessLogic.Contarct;
using BusinessLogic.DTO.RequirementDTO;
using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.DTO.WorkerDTO;
using BusinessLogic.Exceptions;
using BusinessLogic.Repositories.Worker;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Model.Validators.Worker;

namespace BusinessLogic.ContractImplementations.WorkerLogic;

public class WorkerContract(
    IWorkerRepository repository,
    ILogger<WorkerContract> logger,
    IPasswordHasher<RepositoryWorkerDTO> passwordHasher
    ) : IWorkerContract
{
    private readonly IWorkerRepository _repository = repository;
    private readonly ILogger<WorkerContract> _logger = logger;
    private readonly IPasswordHasher<RepositoryWorkerDTO> _passwordHasher = passwordHasher;


    public async Task<List<ResponseWorkerDTO>> GetALLAsync(bool isDelete = false)
    {
        _logger.LogInformation("Call Method GetALLAsync");
        return [.. (await _repository.GetALLAsync(isDelete))
            .Select(x => new ResponseWorkerDTO(x))];
    }

    public async Task<ResponseWorkerDTO> GetAsync(int? id = null, string? login = null, string? email = null)
    {
        _logger.LogInformation("Call Method GetAsync");
        if (id.HasValue || !string.IsNullOrEmpty(login) || !string.IsNullOrEmpty(email))
        {
            var el = await _repository.GetAsync(id, login, email) ?? throw new ElementNotFoundException<RepositoryRequirementDTO>();
            return new ResponseWorkerDTO(el);
        }
        throw new NoNessesaryParameterException(); 
    }

    public async Task CreateAsync(CreateWorkerDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NullEmenemtException<RepositoryWorkerDTO>();

        var validation = dto.ConvertToWorker();
        WorkerValidator validator = new WorkerValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryWorkerDTO>(result.Errors[0].ToString());

        var checkLogin = await _repository.GetAsync(login: dto.Login);
        if (checkLogin is not null)
            throw new ElementAlreadyExistsException<RepositoryWorkerDTO>();

        var checkEmail = await _repository.GetAsync(email: dto.Email);
        if (checkEmail is not null)
            throw new ElementAlreadyExistsException<RepositoryWorkerDTO>();

        var element = new RepositoryWorkerDTO(validation);
        element.Password = _passwordHasher.HashPassword(element, element.Password);

        await _repository.CreateAsync(element);
    }

    public async Task<ResponseWorkerDTO> LoginAsync(string login, string pass)
    {
        _logger.LogInformation("Call Method LoginAsync");
        var loginCheck = await _repository.GetAsync(login: login);
        if (loginCheck is null)
            throw new ElementNotFoundException<RepositoryWorkerDTO>();
        var result = _passwordHasher.VerifyHashedPassword(loginCheck, loginCheck.Password, pass);
        if (result == PasswordVerificationResult.Success)
            return new ResponseWorkerDTO(loginCheck);
        throw new WrongPasswordException<RepositoryWorkerDTO>();
    }

    public async Task UpdateAsync(UpdateWorkerDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NullEmenemtException<RepositoryWorkerDTO>();

        var validation = dto.ConvertToWorker();
        WorkerValidator validator = new WorkerValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new ElementNotValidException<RepositoryWorkerDTO>(result.Errors[0].ToString());

        var checkId = await _repository.GetAsync(id: dto.Id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryWorkerDTO>();

        var checkLogin = await _repository.GetAsync(login: dto.Login);
        if (checkLogin is not null && checkLogin.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryWorkerDTO>();

        var checkEmail = await _repository.GetAsync(email: dto.Email);
        if (checkEmail is not null && checkEmail.Id != dto.Id)
            throw new ElementAlreadyExistsException<RepositoryWorkerDTO>();

        var element = new RepositoryWorkerDTO(validation);
        element.Password = _passwordHasher.HashPassword(element, element.Password);

        await _repository.UpdateAsync(element);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Call Method DeleteAsync");

        var checkId = await _repository.GetAsync(id: id);
        if (checkId is null)
            throw new ElementNotFoundException<RepositoryWorkerDTO>();
        
        if (checkId.IsDelete)
            throw new ElementAlreadyDeleteException<RepositoryWorkerDTO>();

        await _repository.DeleteAsync(id);
    }
}
