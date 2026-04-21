using Model.Enum;

namespace BusinessLogic.DTO.WorkpieceDTO;

public class ResponseWorkpieceDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public int WorkerId { get; set; }

    public ResponseWorkpieceDTO(RepositoryWorkpieceDTO workpiece)
    {
        Id = workpiece.Id;
        Name = workpiece.Name;
        Material = ((MaterialType)workpiece.Material).ToString();
        WorkerId = workpiece.WorkerId;
    }
}
