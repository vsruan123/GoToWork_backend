using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;
using Repository.Repositories.Storekeeper;

namespace Repository.RepositoryImplementations;

public class MachineRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Machine>(context, mapper), IMachineRepository
{

    public async Task<List<RepositoryMachineDTO>> GetALLAsync(int? storekeeperId = null, int? status = null, int? typeMaterial = null)
    {
        return [.. _GetAllAsync((el) =>
        (storekeeperId.HasValue && storekeeperId == el.StorekeeperId || !storekeeperId.HasValue) &&
        (status.HasValue && status == el.Status || !status.HasValue) &&
        (typeMaterial.HasValue && typeMaterial == el.Material || !typeMaterial.HasValue))
            .Select(_mapper.Map<RepositoryMachineDTO>)];
    }

    public async Task<RepositoryMachineDTO> GetAsync(int? id = null, string? serialNumber = null)
    {
        var el = _GetAsync((el) => (id.HasValue && id == el.Id || !id.HasValue) &&
        (!string.IsNullOrEmpty(serialNumber) && serialNumber == el.SerialNumber || string.IsNullOrEmpty(serialNumber)));
        return _mapper.Map<RepositoryMachineDTO>(el);
    }

    public Task CreateAsync(RepositoryMachineDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(RepositoryMachineDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}
