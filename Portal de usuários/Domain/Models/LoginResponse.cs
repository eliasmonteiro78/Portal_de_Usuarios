namespace Portal_de_Usuarios.Models;

public class LoginResponse
{
    public string Token { get; }

    public LoginResponse(string token)
    {
        Token = token;
    }
}
