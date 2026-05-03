namespace Model.Models.Storekeeper;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public List<ProductMachine> Machines { get; set; } = [];
}
