using BusinessLogic.DTO.ProductionProductDTO;
using BusinessLogic.DTO.ProductMachineDTO;

namespace BusinessLogic.DTO.ProductDTO;

public class ResponseProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public List<ResponseProductMachineDTO> Machines { get; set; } = [];
    public List<ResponseProductionProductDTO> Productions { get; set; } = [];


    public ResponseProductDTO(RepositoryProductDTO product)
    {
        Id = product.Id;
        Name = product.Name;
        ProductNumber = product.ProductNumber;
        Description = product.Description;
        StorekeeperId = product.StorekeeperId;
        Machines = [.. product.Machines.Select(x => new ResponseProductMachineDTO(x))];
        Productions = [.. product.Productions.Select(x => new ResponseProductionProductDTO(x))];
    }
}