using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class CreateRequirementDTO
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TypeExecution { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public int ProductId { get; set; }

    public Requirement ConvertToRequirement()
    {
        return new Requirement
        {
            Title = Title,
            Description = Description,
            TypeExecution = Enum.Parse<TypeExecution>(TypeExecution),
            DateAccepted = DateTime.Now,
            StorekeeperId = StorekeeperId,
            ProductId = ProductId
        };
    }
}
