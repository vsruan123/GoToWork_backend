using BusinessLogic.DTO.ProductionProductDTO;

namespace BusinessLogic.Repositories.Worker;

public interface IProductionProductRepository
{
    Task LinkProductionToProduct(int productionId, int productId);
    Task<RepositoryProductionProductDTO> GetProductionProduct(int productionId, int productId);
}
