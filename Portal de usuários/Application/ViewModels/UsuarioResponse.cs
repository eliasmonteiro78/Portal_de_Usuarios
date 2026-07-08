namespace Portal_de_Usuarios.ViewModel;

public class UsuarioResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string DataNascimento { get; set; } = string.Empty;
    public bool Admin { get; set; }
}
