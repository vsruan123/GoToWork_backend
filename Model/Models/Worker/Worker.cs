namespace Model.Models.Worker;

public class Worker
{
    public int Id { get; set; }
    public string FIO { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public bool IsDelete { get; set; }
}
