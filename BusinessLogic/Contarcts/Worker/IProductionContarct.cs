using BusinessLogic.DTO.ProductDTO;

namespace BusinessLogic.Contarct;

public interface IProductionContarct
{
    Task<List<ResponseProductionDTO>> GetALLAsync(int? workerId = null/*еще дописать про время*/);
    Task<ResponseProductionDTO> GetAsync(int? id = null, string? productionNumber = null);
    Task CreateAsync(CreateProductionDTO dto);
    Task UpdateAsync(UpdateProductionDTO dto);
    Task DeleteAsync(int id);
}
