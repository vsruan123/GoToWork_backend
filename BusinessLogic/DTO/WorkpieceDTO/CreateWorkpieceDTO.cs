using Model.Enum;
using Model.Models.Worker;

namespace BusinessLogic.DTO.WorkpieceDTO;

public class CreateWorkpieceDTO
{
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public int WorkerId { get; set; }

    public Workpiece ConvertToWorkpiece()
    {
        return new Workpiece
        {
            Name = Name,
            Material = Enum.Parse<MaterialType>(Material),
            WorkerId = WorkerId,
        };
    }
}
