namespace Report;

public interface IReportStructure
{
    string Header { get; }
    Dictionary<string, object> GetDictionary();
}
