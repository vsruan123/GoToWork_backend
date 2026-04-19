using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class UpdateRequirementDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TypeExecution { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public int ProductId { get; set; }

    public Requirement ConvertToRequirement()
    {
        return new Requirement
        {
            Id = Id,
            Title = Title,
            Description = Description,
            TypeExecution = Enum.Parse<TypeExecution>(TypeExecution),
            StorekeeperId = StorekeeperId,
            ProductId = ProductId
        };
    }
}
