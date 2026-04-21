using BusinessLogic.DTO.WorkpieceDTO;

namespace BusinessLogic.Contarct;

public interface IWorkpieceContarct
{
    Task<List<ResponseWorkpieceDTO>> GetALLAsync(int? workerId = null, string? material = null);
    Task<ResponseWorkpieceDTO> GetAsync(int? id = null, string? name = null);
    Task CreateAsync(CreateWorkpieceDTO dto);
    Task UpdateAsync(UpdateWorkpieceDTO dto);
    Task DeleteAsync(int id);
}
