using BusinessLogic.DTO.ProductionProductDTO;
using BusinessLogic.DTO.ProductMachineDTO;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductDTO;

public class RepositoryProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public string StorekeeperName { get; set; } = string.Empty;
    public List<RepositoryProductMachineDTO> Machines { get; set; } = [];
    public List<RepositoryProductionProductDTO> Productions { get; set; } = [];

    public RepositoryProductDTO() { }

    public RepositoryProductDTO(Product product)
    {
        Id = product.Id;
        Name = product.Name;
        ProductNumber = product.ProductNumber;
        Description = product.Description;
        StorekeeperId = product.StorekeeperId;
        Machines = [.. product.Machines.Select(x => new RepositoryProductMachineDTO(x))];
    }
}
