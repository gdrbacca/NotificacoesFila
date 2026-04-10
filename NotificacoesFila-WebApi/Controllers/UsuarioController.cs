using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Notificacoes.Dominio.Contratos.Usuario;
using Notificacoes.Dominio.Interfaces;
using Notificacoes.Dominio.Servicos.Modulos;

namespace NotificacoesFila_WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioServico _usuarioServico;
    public UsuarioController(IUsuarioServico usuarioServico)
    {
        _usuarioServico = usuarioServico;
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar([FromBody] CriarUsuarioContrato usuario)
    {
        try
        {
            var retorno = await _usuarioServico.CadastrarUsuarioAsync(usuario);

            if (retorno.Sucesso)
            {
                return CreatedAtAction(nameof(Cadastrar), new { id = retorno.Id }, retorno);
            }
            else
            {
                return BadRequest(retorno.MensagemErro);
            }
        } catch(Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, $"Erro ao alterar estoque: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterUsuario([FromRoute] Guid id)
    {
        try
        {
            var retorno = await _usuarioServico.ObterUsuariosAsync(id);

            if (retorno is null)
            {
                return NotFound();
            }

            return Ok(retorno);

        } catch(Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

}
