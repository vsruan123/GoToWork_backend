namespace Report.Entity;

public class ReportEntity
{
    public string HeaderBeforeTable { get; set; }
    public List<string> TableHeaders { get; set; }
    public List<List<string>> TableData { get; set; }
}
