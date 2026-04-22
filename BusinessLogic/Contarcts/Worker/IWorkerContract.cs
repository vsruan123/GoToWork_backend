using BusinessLogic.DTO.WorkerDTO;

namespace BusinessLogic.Contarct;

public interface IWorkerContract
{
    Task<List<ResponseWorkerDTO>> GetALLAsync(bool isDelete = false);
    Task<ResponseWorkerDTO> GetAsync(int? id = null, string? login = null, string? email = null);
    Task<ResponseWorkerDTO> LoginAsync(string login, string pass);
    Task CreateAsync(CreateWorkerDTO dto);
    Task UpdateAsync(UpdateWorkerDTO dto);
    Task DeleteAsync(int id);
}
