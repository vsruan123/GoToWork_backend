using BusinessLogic.Contarct;
using BusinessLogic.DTO.WorkerDTO;
using Microsoft.Extensions.Logging;
using Model.Validators.Worker;
using BusinessLogic.Repositories.Worker;

namespace BusinessLogic.ContractImplementations.WorkerLogic;

public class WorkerContract(IWorkerRepository repository, ILogger<WorkerContract> logger) : IWorkerContract
{
    private readonly IWorkerRepository _repository = repository;
    private readonly ILogger<WorkerContract> _logger = logger;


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
            var el = await _repository.GetAsync(id, login, email) ?? throw new NotImplementedException(); // ?? ENF ;
            return new ResponseWorkerDTO(el);
        }
        throw new NotImplementedException(); //throw NNP; 
    }

    public async Task CreateAsync(CreateWorkerDTO dto)
    {
        _logger.LogInformation("Call Method CreateAsync");
        if (dto is null) throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToWorker();
        WorkerValidator validator = new WorkerValidator();
        var result = validator.Validate(validation);
        if (!result.IsValid)
            throw new NotImplementedException(); //throw ENV; 

        var checkLogin = await _repository.GetAsync(login: dto.Login);
        if (checkLogin is not null)
            throw new NotImplementedException(); //throw EAE; 

        var checkEmail = await _repository.GetAsync(email: dto.Email);
        if (checkEmail is not null)
            throw new NotImplementedException(); //throw EAE;

        await _repository.CreateAsync(new RepositoryWorkerDTO(validation));
    }

    public async Task<bool> LoginAsync(string login, string pass)
    {
        _logger.LogInformation("Call Method LoginAsync");
        var loginCheck = await _repository.GetAsync(login: login);
        if (loginCheck is null)
            throw new NotImplementedException(); // throw ENF;
        return await _repository.LoginAsync(login, pass);
        //throw new NotImplementedException();
    }

    public async Task UpdateAsync(UpdateWorkerDTO dto)
    {
        _logger.LogInformation("Call Method UpdateAsync");
        if (dto is null)
            throw new NotImplementedException(); //throw EN; 

        var validation = dto.ConvertToWorker();
        WorkerValidator validator = new WorkerValidator();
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

        await _repository.UpdateAsync(new RepositoryWorkerDTO(validation));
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
