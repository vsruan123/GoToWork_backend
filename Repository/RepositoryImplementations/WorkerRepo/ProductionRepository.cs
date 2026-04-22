using AutoMapper;
using BusinessLogic.DTO.ProductionDTO;
using BusinessLogic.Repositories.Worker;
using Repository;
using Repository.Domain.Worker;

namespace BusinessLogic.RepositoryImplementations.WorkerRepo;

public class ProductionRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Production>(context, mapper), IProductionRepository
{
    public async Task<List<RepositoryProductionDTO>> GetALLAsync(int? workerId = null)
    {
        try
        {
            return [.. _GetAllAsync(el =>
                    workerId.HasValue && workerId == el.WorkerId || !workerId.HasValue
                )
                .Select(_mapper.Map<RepositoryProductionDTO>)];
        }
        catch {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryProductionDTO> GetAsync(int? id = null, string? productionNumber = null)
    {
        try
        {
            var el = _GetAsync(el =>
                    (id.HasValue && id == el.Id || !id.HasValue) &&
                    (!string.IsNullOrEmpty(productionNumber) && productionNumber == el.ProductionNumber || string.IsNullOrEmpty(productionNumber))
                );
            return _mapper.Map<RepositoryProductionDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public Task LinkToProduct(int productionId, int productId)
    {
        throw new NotImplementedException();
    }

    public async Task CreateAsync(RepositoryProductionDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Production>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryProductionDTO dto)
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
