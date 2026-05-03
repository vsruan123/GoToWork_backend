namespace API.ResponseModels;

public class MachineProductionResponse
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    public MachineResponse? Machine { get; set; }
    public ProductionResponse? Production { get; set; }
}