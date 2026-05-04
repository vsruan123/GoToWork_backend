using AutoMapper;
using BusinessLogic.DTO.ProductionProductDTO;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.RepositoryImplementations;
using Repository.Domain.Worker;

namespace Repository.RepositoryImplementations.WorkerRepo;

public class ProductionProductRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<ProductionProduct>(context, mapper), IProductionProductRepository
{
    public async Task<RepositoryProductionProductDTO> GetProductionProduct(int productionId, int productId)
    {
        return _mapper.Map<RepositoryProductionProductDTO>(_GetAsync(x => x.ProductId == productId && x.ProductionId == productionId));
    }

    public async Task LinkProductionToProduct(int productionId, int productId)
    {
        try
        {
            _AddAsync(new ProductionProduct
            {
                ProductId = productId,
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
