using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.RequirementDTO;

public class RepositoryRequirementDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TypeExecution { get; set; }
    public DateTime DateAccepted { get; set; }
    public int StorekeeperId { get; set; }
    public int ProductId { get; set; }

    public RepositoryRequirementDTO() {
    
    }

    public RepositoryRequirementDTO(Requirement requirement)
    {
        Id = requirement.Id;
        Title = requirement.Title;
        Description = requirement.Description;
        TypeExecution = (int)requirement.TypeExecution;
        DateAccepted = requirement.DateAccepted;
        StorekeeperId = requirement.StorekeeperId;
        ProductId = requirement.ProductId;
    }
}
