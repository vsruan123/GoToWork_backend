using AutoMapper;
using BusinessLogic.DTO.MachineProductionDTO;
using BusinessLogic.Repositories;
using BusinessLogic.RepositoryImplementations;
using Repository.Domain.Storekeeper;

namespace Repository.RepositoryImplementations;

public class MachineProductionRepository(ApplicationDbContext context, IMapper mapper)
    : BaseRepository<MachineProduction>(context, mapper), IMachineProductionRepository
{
    public async Task<RepositoryMachineProductionDTO?> GetMachineProduction(int machineId, int productionId)
    {
        var entity = _GetAsync(x => x.MachineId == machineId && x.ProductionId == productionId);
        return _mapper.Map<RepositoryMachineProductionDTO?>(entity);
    }

    public async Task LinkMachineToProduction(int machineId, int productionId)
    {
        try
        {
            _AddAsync(new MachineProduction
            {
                MachineId = machineId,
                ProductionId = productionId
            });
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}