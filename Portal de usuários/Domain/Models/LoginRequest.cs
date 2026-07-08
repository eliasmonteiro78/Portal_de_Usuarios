using Swashbuckle.AspNetCore.Annotations;

namespace Portal_de_Usuarios.Models;

public class LoginRequest
{
    [SwaggerSchema("Email do usuário")]
    public string Email { get; set; } = string.Empty;

    [SwaggerSchema("Senha do usuário")]
    public string Senha { get; set; } = string.Empty;
}
