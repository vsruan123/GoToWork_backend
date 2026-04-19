using BusinessLogic.DTO.StorekeeperDTO;

namespace BusinessLogic.Contarct;

public interface IStorekeeperContarct
{
    Task<List<ResponseStorekeeperDTO>> GetALLAsync(bool isDelete = false);
    Task<ResponseStorekeeperDTO> GetAsync(int? id = null, string? login = null, string? email = null);
    Task<bool> LoginAsync(string login, string pass);
    Task CreateAsync(CreateStorekeeperDTO dto);
    Task UpdateAsync(UpdateStorekeeperDTO dto);
    Task DeleteAsync(int id);
}
