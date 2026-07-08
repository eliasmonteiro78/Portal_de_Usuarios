using Portal_de_Usuarios.Models;

namespace Portal_de_Usuarios.Interface;

public interface IUsuarioService
{
    Task<List<Usuarios>> ListarAsync();
    Task<Usuarios?> BuscarPorIdAsync(int id);
    Task<Usuarios> CriarUsuariosAsync(Usuarios usuario);
    Task AtualizarAsync(int id, Usuarios usuario);

}