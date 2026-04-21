using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.DTO.WorkerDTO;

namespace BusinessLogic.Contarct;

public interface IWorkerContarct
{
    Task<List<ResponseWorkerDTO>> GetALLAsync(bool isDelete = false);
    Task<ResponseWorkerDTO> GetAsync(int? id = null, string? login = null, string? email = null);
    Task<bool> LoginAsync(string login, string pass);
    Task CreateAsync(CreateWorkerDTO dto);
    Task UpdateAsync(UpdateWorkerDTO dto);
    Task DeleteAsync(int id);
}
