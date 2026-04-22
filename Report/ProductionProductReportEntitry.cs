
namespace Report;

public class ProductionProductReportEntitry : IReportStructure
{
    private string ProductionNumber { get; set; }
    private string ProductName { get; set; }
    private int ProductNumber { get; set; }
    private string ProductDescription { get; set; }

    public string Header => $"номер производства {ProductionNumber}";

    public Dictionary<string, object> GetDictionary()
    {
        return new Dictionary<string, object> {
            ["название"] = ProductName,
            ["номер"] = ProductNumber,
            ["описание"] = ProductDescription,
        };
    }
}
