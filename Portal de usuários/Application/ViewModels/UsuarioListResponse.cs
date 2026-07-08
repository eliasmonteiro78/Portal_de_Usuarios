namespace Portal_de_Usuarios.ViewModel;

public class UsuarioListResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Admin { get; set; }
}
