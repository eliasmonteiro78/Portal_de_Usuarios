using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal_de_Usuarios.ViewModel;
using Portal_de_Usuarios.Interface;
using Portal_de_Usuarios.Models;

namespace Portal_de_Usuarios.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioListResponse>>> GetUsuarios()
    {
        var usuarios = await _usuarioService.ListarAsync();

        return Ok(usuarios.Select(u => new UsuarioListResponse
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Admin = u.Admin
        }));
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Usuarios>> GetUsuario(int Id)
    {

        var usuario = await _usuarioService.BuscarPorIdAsync(Id);

        if (usuario == null)
            return NotFound();

        return Ok(new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            CPF = usuario.CPF,
            Email = usuario.Email,
            Sexo = usuario.Sexo,
            DataNascimento = usuario.DataNascimento.ToString("dd/MM/yyyy"),
            Admin = usuario.Admin
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> PostUsuarios(Usuarios usuario)
    {
        try
        {
            var criado = await _usuarioService.CriarUsuariosAsync(usuario);

            return CreatedAtAction(
                nameof(GetUsuario),
                new { id = criado.Id },
                new
                {
                    criado.Id,
                    criado.Nome,
                    criado.CPF,
                    criado.Email,
                    DataNascimento = criado.DataNascimento.ToString("dd/MM/yyyy"),
                    criado.Sexo,
                    criado.Admin
                }
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse
            {
                codigo = 400,
                Mensagem = ex.Message
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{Id}")]
    public async Task<ActionResult<Usuarios>> PutUsuarios(int Id, Usuarios usuario)
    {
        try
        {
            await _usuarioService.AtualizarAsync(Id, usuario);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse
            {
                codigo = 400,
                Mensagem = ex.Message
            });

        }
    }
}
