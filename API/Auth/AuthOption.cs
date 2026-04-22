using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace API.Auth;

public class AuthOption
{
    public const string ISSUER = "GoToWork_AuthServer";
    public const string AUDIENCE = "GoToWork_AuthClient";
    public const string KEY = "GoToWork_SecretKey_ForJWTToken_Bearer";

    public static SymmetricSecurityKey GetSymmetricSecurityKey() => new(Encoding.UTF8.GetBytes(KEY));
}
