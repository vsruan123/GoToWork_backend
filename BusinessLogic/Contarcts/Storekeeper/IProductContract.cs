using BusinessLogic.DTO.StorekeeperDTO;

namespace BusinessLogic.Contarct;

public interface IProductContract
{
    Task<List<ResponseProductDTO>> GetALLAsync(int? storekeeperId = null);
    Task<ResponseProductDTO> GetAsync(int? id = null, string? name = null, string? productNumber = null);
    Task CreateAsync(CreateProductDTO dto);
    Task UpdateAsync(UpdateProductDTO dto);
    Task DeleteAsync(int id);
}
