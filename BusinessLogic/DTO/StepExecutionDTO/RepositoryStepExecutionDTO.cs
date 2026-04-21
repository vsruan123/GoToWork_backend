using Model.Models.Worker;

namespace BusinessLogic.DTO.StepExecutionDTO;

public class RepositoryStepExecutionDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TimeSpan PlannedDuraion { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public int ProductionId { get; set; }

    public RepositoryStepExecutionDTO() {
    
    }

    public RepositoryStepExecutionDTO(StepExecution stepExecution)
    {
        Id = stepExecution.Id;
        Name = stepExecution.Name;
        Description = stepExecution.Description;
        PlannedDuraion = stepExecution.PlannedDuraion;
        DateStart = stepExecution.DateStart;
        DateEnd = stepExecution.DateEnd;
        WorkerId = stepExecution.WorkerId;
        ProductionId = stepExecution.ProductionId;
    }
}
