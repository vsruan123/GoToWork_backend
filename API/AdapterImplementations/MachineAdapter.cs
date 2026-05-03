using API.Adapters;
using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.Contarct;
using BusinessLogic.DTO.MachineDTO;

namespace API.AdapterImplementations;

public class MachineAdapter : IMachineAdapter
{
    private readonly IMachineContract _contract;
    private readonly ILogger<MachineAdapter> _logger;
    private readonly IMapper _mapper;

    public MachineAdapter(IMachineContract contract, ILogger<MachineAdapter> logger, IMapper mapper)
    {
        _contract = contract;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<OperationResponse> GetMachinesAsync(int? storekeeperId, string? status, string? typeMaterial)
    {
        try
        {
            _logger.LogInformation("GetMachinesAsync");
            var list = await _contract.GetALLAsync(storekeeperId, status, typeMaterial);
            return OperationResponse.OK(list.Select(_mapper.Map<MachineResponse>));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetMachineByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("GetMachineByIdAsync");
            var el = await _contract.GetAsync(id: id);
            return OperationResponse.OK(_mapper.Map<MachineResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> GetMachineBySerialNumberAsync(string serialNumber)
    {
        try
        {
            _logger.LogInformation("GetMachineBySerialNumberAsync");
            var el = await _contract.GetAsync(serialNumber: serialNumber);
            return OperationResponse.OK(_mapper.Map<MachineResponse>(el));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> CreateMachineAsync(CreateMachineRequest? createMachineRequest)
    {
        if (createMachineRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("CreateMachineAsync");
            await _contract.CreateAsync(_mapper.Map<CreateMachineDTO>(createMachineRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> UpdateMachineAsync(UpdateMachineRequest? updateMachineRequest)
    {
        if (updateMachineRequest is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("UpdateMachineAsync");
            await _contract.UpdateAsync(_mapper.Map<UpdateMachineDTO>(updateMachineRequest));
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> DeleteMachineAsync(int id)
    {
        try
        {
            _logger.LogInformation("DeleteMachineAsync");
            await _contract.DeleteAsync(id);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }

    public async Task<OperationResponse> LinkMachineToProductionAsync(CreateMachineProductionRequest? request)
    {
        if (request is null)
            return OperationResponse.BadRequest("Request cannot be null");

        try
        {
            _logger.LogInformation("LinkMachineToProductionAsync");
            await _contract.LinkToProduction(request.MachineId, request.ProductionId);
            return OperationResponse.NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return OperationResponse.BadRequest(ex.Message);
        }
    }
}