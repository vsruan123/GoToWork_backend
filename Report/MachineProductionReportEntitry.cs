
namespace Report;

public class MachineProductionReportEntitry : IReportStructure
{
    private int MachineSerialNumber { get; set; }
    private string ProductionNumber { get; set; }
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
