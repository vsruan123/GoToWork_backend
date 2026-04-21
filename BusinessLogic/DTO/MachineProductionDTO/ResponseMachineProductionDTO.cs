namespace BusinessLogic.DTO.MachineProductionDTO;

public class ResponseMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public ResponseMachineProductionDTO(RepositoryMachineProductionDTO productMachine)
    {
        ProductionId = productMachine.ProductionId;
        MachineId = productMachine.MachineId;
    }

}
