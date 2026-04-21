using Model.Models.Worker;

namespace BusinessLogic.DTO.StepExecutionDTO;

public class UpdateStepExecutionDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TimeSpan PlannedDuraion { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public int ProductionId { get; set; }

    public StepExecution ConvertToStepExecution()
    {
        return new StepExecution
        {
            Id = Id,
            Name = Name,
            Description = Description,
            PlannedDuraion = PlannedDuraion,
            DateStart = DateStart,
            DateEnd = DateEnd,
            WorkerId = WorkerId,
            ProductionId = ProductionId,
        };
    }
}
