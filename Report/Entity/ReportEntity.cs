namespace Report.Entity;

public class ReportEntity
{
    public string HeaderBeforeTable { get; set; } = string.Empty;
    public List<string> TableHeaders { get; set; } = [];
    public List<List<string>> TableData { get; set; } = [];
}
