using BusinessLogic.DTO.ProductionDTO;

namespace BusinessLogic.Contarct;

public interface IProductionContract
{
    Task<List<ResponseProductionDTO>> GetALLAsync(int? workerId = null/*еще дописать про время*/);
    Task<ResponseProductionDTO> GetAsync(int? id = null, string? productionNumber = null);
    Task LinkToProduct(int productionId, int productId);
    Task CreateAsync(CreateProductionDTO dto);
    Task UpdateAsync(UpdateProductionDTO dto);
    Task DeleteAsync(int id);
}
