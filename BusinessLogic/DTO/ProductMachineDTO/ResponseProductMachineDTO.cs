using BusinessLogic.DTO.MachineDTO;

namespace BusinessLogic.DTO.ProductMachineDTO;

public class ResponseProductMachineDTO
{
    public int ProductId { get; set; }
    public int MachineId { get; set; }
    public ResponseMachineDTO Machine { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public ResponseProductMachineDTO(RepositoryProductMachineDTO productMachine)
    {
        ProductId = productMachine.ProductId;
        MachineId = productMachine.MachineId;
        Machine = new ResponseMachineDTO(productMachine.Machine);
    }

}
