using Model.Enum;
using Model.Models.Worker;

namespace BusinessLogic.DTO.WorkpieceDTO;

public class RepositoryWorkpieceDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Material { get; set; }
    public int WorkerId { get; set; }

    public RepositoryWorkpieceDTO() {
    
    }

    public RepositoryWorkpieceDTO(Workpiece workpiece)
    {
        Id = workpiece.Id;
        Name = workpiece.Name;
        Material = (int)workpiece.Material;
        WorkerId = workpiece.WorkerId;
    }
}
