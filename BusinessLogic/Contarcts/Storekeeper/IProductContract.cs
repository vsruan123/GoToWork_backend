using BusinessLogic.DTO.ProductDTO;

namespace BusinessLogic.Contarct;

public interface IProductContract
{
    Task<List<ResponseProductDTO>> GetALLAsync(int? storekeeperId = null);
    Task<ResponseProductDTO> GetAsync(int? id = null, string? name = null, string? productNumber = null);
    Task LinkToProduction(int productionId, int productId);
    Task CreateAsync(CreateProductDTO dto);
    Task UpdateAsync(UpdateProductDTO dto);
    Task DeleteAsync(int id);
}
