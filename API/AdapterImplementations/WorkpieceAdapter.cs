using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.WorkpieceDTO;

namespace API.AdapterImplementations;

public class WorkpieceAdapter(IWorkpieceContract contract, ILogger<WorkpieceAdapter> logger, IMapper mapper) : IWorkpieceAdapter
{
    private readonly IWorkpieceContract _contract = contract;
    private readonly ILogger<WorkpieceAdapter> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<OperationResponse> GetWorkpiecesAsync(int? workerId, string? material)
    {
        try
        {
            _logger.LogInformation("GetWorkpiecesAsync");
            var list = await _contract.GetALLAsync(workerId, material);
            return OperationResponse.OK(list.Select(_mapper.Map<WorkpieceResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetWorkpieceByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetWorkpieceByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<WorkpieceResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetWorkpieceByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("GetWorkpieceByTitleAsync");
            var el = await _contract.GetAsync(name: name);
            return OperationResponse.OK(_mapper.Map<WorkpieceResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateWorkpieceAsync(CreateWorkpieceRequest? createWorkpieceRequest)
    {
        if (createWorkpieceRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateWorkpieceAsync");
            await _contract.CreateAsync(_mapper.Map<CreateWorkpieceDTO>(createWorkpieceRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateWorkpieceAsync(UpdateWorkpieceRequest? updateWorkpieceRequest)
    {
        if (updateWorkpieceRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateWorkpieceAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateWorkpieceDTO>(updateWorkpieceRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteWorkpieceAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteWorkpieceAsync");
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
