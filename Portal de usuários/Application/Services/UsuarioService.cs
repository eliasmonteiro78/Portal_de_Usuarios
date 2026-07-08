using Portal_de_Usuarios.Interface;
using Portal_de_Usuarios.Models;
using System.Text.RegularExpressions;

namespace Portal_de_Usuarios.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<List<Usuarios>> ListarAsync()
    {
        return await _usuarioRepository.ObterTodosAsync();
    }

    public async Task<Usuarios?> BuscarPorIdAsync(int id)
    {
        return await _usuarioRepository.ObterPorIdAsync(id);
    }

    public async Task<Usuarios> CriarUsuariosAsync(Usuarios usuario)
    {
        ValidarEmail(usuario.Email);
        ValidarCPF(usuario.CPF);
        ValidarSenha(usuario.Senha);

        usuario.CPF = usuario.CPF.Replace(".", "").Replace("-", "").Trim();

        await ValidarCpfUnicoAsync(usuario.CPF);
        await ValidarEmailUnicoAsync(usuario.Email);

        usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);

        await _usuarioRepository.AdicionarAsync(usuario);
        await _usuarioRepository.SalvarAsync();
        return usuario;
    }

    public async Task AtualizarAsync(int id, Usuarios usuario)
    {
        var usuarioExistente = await _usuarioRepository.ObterPorIdAsync(id);

        if (usuarioExistente == null)
        {
            throw new KeyNotFoundException($"Usuário com ID {id} não foi encontrado.");
        }

        ValidarEmail(usuario.Email);
        ValidarCPF(usuario.CPF);

        usuario.CPF = usuario.CPF.Replace(".", "").Replace("-", "").Trim();

        await ValidarCpfUnicoAsync(usuario.CPF, id);
        await ValidarEmailUnicoAsync(usuario.Email, id);

        usuarioExistente.Nome = usuario.Nome;
        usuarioExistente.CPF = usuario.CPF;
        usuarioExistente.Email = usuario.Email;
        usuarioExistente.Sexo = usuario.Sexo;
        usuarioExistente.DataNascimento = usuario.DataNascimento;
        usuarioExistente.Admin = usuario.Admin;

        if (!string.IsNullOrEmpty(usuario.Senha))
        {
            ValidarSenha(usuario.Senha);
            usuarioExistente.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
        }

        _usuarioRepository.Atualizar(usuarioExistente);
        await _usuarioRepository.SalvarAsync();
    }

    private void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("O email é obrigatório.");
        }

        var emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, emailRegex))
        {
            throw new ArgumentException("O email fornecido é inválido.");
        }
    }

    private void ValidarCPF(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new ArgumentException("O CPF é obrigatório.");
        }

        cpf = cpf.Replace(".", "").Replace("-", "").Trim();

        if (cpf.Length != 11)
        {
            throw new ArgumentException("O CPF deve conter 11 dígitos.");
        }

        if (!cpf.All(char.IsDigit))
        {
            throw new ArgumentException("O CPF deve conter apenas números.");
        }

        if (cpf.Distinct().Count() == 1)
        {
            throw new ArgumentException("O CPF não pode ter todos os dígitos iguais.");
        }

        var multiplicador1 = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        var multiplicador2 = new int[] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        var tempCpf = cpf.Substring(0, 9);
        var soma = 0;

        for (int i = 0; i < 9; i++)
        {
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];
        }

        var resto = soma % 11;
        resto = resto < 2 ? 0 : 11 - resto;

        var digito = resto.ToString();
        tempCpf += digito;
        soma = 0;

        for (int i = 0; i < 10; i++)
        {
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];
        }

        resto = soma % 11;
        resto = resto < 2 ? 0 : 11 - resto;
        digito += resto.ToString();

        if (!cpf.EndsWith(digito))
        {
            throw new ArgumentException("O CPF fornecido é inválido.");
        }
    }

    private void ValidarSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
        {
            throw new ArgumentException("A senha é obrigatória.");
        }

        if (senha.Length < 6)
        {
            throw new ArgumentException("A senha deve ter no mínimo 6 caracteres.");
        }
    }

    private async Task ValidarCpfUnicoAsync(string cpf, int? usuarioIdExcluir = null)
    {
        var cpfLimpo = cpf.Replace(".", "").Replace("-", "").Trim();
        var usuarioComCpf = await _usuarioRepository.ObterPorCpfAsync(cpfLimpo);

        if (usuarioComCpf != null && usuarioComCpf.Id != usuarioIdExcluir)
        {
            throw new ArgumentException("Já existe um usuário cadastrado com este CPF.");
        }
    }

    private async Task ValidarEmailUnicoAsync(string email, int? usuarioIdExcluir = null)
    {
        var usuarioComEmail = await _usuarioRepository.ObterPorEmailAsync(email);

        if (usuarioComEmail != null && usuarioComEmail.Id != usuarioIdExcluir)
        {
            throw new ArgumentException("Já existe um usuário cadastrado com este email.");
        }
    }
}
