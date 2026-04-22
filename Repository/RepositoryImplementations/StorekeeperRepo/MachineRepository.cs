using AutoMapper;
using BusinessLogic.DTO.MachineDTO;
using BusinessLogic.Repositories.Storekeeper;
using Repository;
using Repository.Domain.Storekeeper;

namespace BusinessLogic.RepositoryImplementations.StorekeeperRepo;

public class MachineRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Machine>(context, mapper), IMachineRepository
{

    public async Task<List<RepositoryMachineDTO>> GetALLAsync(int? storekeeperId = null, int? status = null, int? typeMaterial = null)
    {
        try
        {
            return [.. _GetAllAsync(el =>
                (storekeeperId.HasValue && storekeeperId == el.StorekeeperId || !storekeeperId.HasValue) &&
                (status.HasValue && status == el.Status || !status.HasValue) &&
                (typeMaterial.HasValue && typeMaterial == el.Material || !typeMaterial.HasValue))
                    .Select(_mapper.Map<RepositoryMachineDTO>)];
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryMachineDTO> GetAsync(int? id = null, string? serialNumber = null)
    {
        try
        {
            var el = _GetAsync(el => (id.HasValue && id == el.Id || !id.HasValue) &&
            (!string.IsNullOrEmpty(serialNumber) && serialNumber == el.SerialNumber || string.IsNullOrEmpty(serialNumber)));
            return _mapper.Map<RepositoryMachineDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task CreateAsync(RepositoryMachineDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Machine>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryMachineDTO dto)
    {
        try
        {
            var exist = _GetAsync(el => el.Id == dto.Id);
            _mapper.Map(dto, exist);
            _UpdateAsync(exist);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var exist = _GetAsync(el => el.Id == id);
            _DeleteAsync(exist);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
