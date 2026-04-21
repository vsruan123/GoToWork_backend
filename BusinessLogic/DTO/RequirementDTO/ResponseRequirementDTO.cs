using Model.Enum;

namespace BusinessLogic.DTO.RequirementDTO;

public class ResponseRequirementDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TypeExecution { get; set; }
    public DateTime DateAccepted { get; set; }
    public int StorekeeperId { get; set; }
    public int ProductId { get; set; }

    public ResponseRequirementDTO(RepositoryRequirementDTO requirement)
    {
        Id = requirement.Id;
        Title = requirement.Title;
        Description = requirement.Description;
        TypeExecution = ((TypeExecution)requirement.TypeExecution).ToString();
        DateAccepted = requirement.DateAccepted;
        StorekeeperId = requirement.StorekeeperId;
        ProductId = requirement.ProductId;
    }
}
