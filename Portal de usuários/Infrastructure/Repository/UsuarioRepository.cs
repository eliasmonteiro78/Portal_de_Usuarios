
using Microsoft.EntityFrameworkCore;
using Portal_de_Usuarios.Data;
using Portal_de_Usuarios.Interface;
using Portal_de_Usuarios.Models;

namespace Portal_de_Usuarios.Repository;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Usuarios>> ObterTodosAsync()
    {
        return await _context.Usuarios.ToListAsync();
    }

    public async Task<Usuarios?> ObterPorIdAsync(int Id)
    {
        return await _context.Usuarios.FindAsync(Id);
    }

    public async Task<Usuarios?> ObterPorCpfAsync(string cpf)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.CPF == cpf);
    }

    public async Task<Usuarios?> ObterPorEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AdicionarAsync(Usuarios usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
    }

    public void Atualizar(Usuarios usuario)
    {
        _context.Usuarios.Update(usuario);
    }

    public void Remover(Usuarios usuario)
    {
        _context.Usuarios.Remove(usuario);
    }

    public async Task<bool> SalvarAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
