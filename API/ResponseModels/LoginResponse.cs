namespace API.ResponseModels;

public class LoginResponse
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
