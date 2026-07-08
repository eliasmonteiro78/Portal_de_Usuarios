
using Portal_de_Usuarios.Models;

namespace Portal_de_Usuarios.Interface;

public interface IUsuarioRepository
{
    Task<List<Usuarios>> ObterTodosAsync();
    Task<Usuarios?> ObterPorIdAsync(int id);
    Task<Usuarios?> ObterPorCpfAsync(string cpf);
    Task<Usuarios?> ObterPorEmailAsync(string email);
    Task AdicionarAsync(Usuarios usuario);
    void Atualizar(Usuarios usuario);
    void Remover(Usuarios usuario);
    Task<bool> SalvarAsync();
}
