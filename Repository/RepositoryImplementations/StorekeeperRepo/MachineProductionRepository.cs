using AutoMapper;
using BusinessLogic.DTO.MachineProductionDTO;
using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.RepositoryImplementations;
using Repository.Domain.Storekeeper;

namespace Repository.RepositoryImplementations.StorekeeperRepo;

public class MachineProductionRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<MachineProduction>(context, mapper), IMachineProductionRepository
{
    public async Task<RepositoryMachineProductionDTO> GetMachineProduction(int machineId, int productionId)
    {
        return _mapper.Map<RepositoryMachineProductionDTO>(_GetAsync(x => x.MachineId == machineId && x.ProductionId == productionId));
    }

    public async Task LinkMachineToProduction(int machineId, int productionId)
    {
        try
        {
            _AddAsync(new MachineProduction
            {
                MachineId = machineId,
                ProductionId = productionId,
            });
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
