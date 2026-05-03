using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.RequirementDTO;

public class UpdateRequirementDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TypeExecution { get; set; } = string.Empty;
    public DateTime DateAccepted { get; set; }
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
            DateAccepted = DateAccepted,
            StorekeeperId = StorekeeperId,
            ProductId = ProductId
        };
    }
}
