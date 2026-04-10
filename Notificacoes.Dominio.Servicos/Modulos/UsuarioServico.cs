using Microsoft.EntityFrameworkCore;
using Notificacoes.Dominio.Contratos;
using Notificacoes.Dominio.Contratos.Eventos;
using Notificacoes.Dominio.Contratos.Usuario;
using Notificacoes.Dominio.Interfaces;
using Notificacoes.Dominio.Modelos;
using Notificacoes.Infra.Database.Contextos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Servicos.Modulos;

public class UsuarioServico : IUsuarioServico
{
    private readonly AppDbContext _context;
    private readonly INotificacaoPublisher _notificacao;
    public UsuarioServico(AppDbContext context, INotificacaoPublisher notificacao)
    {
        _context = context;
        _notificacao = notificacao;
    }

    public async Task<RetornoBaseContrato> CadastrarUsuarioAsync(CriarUsuarioContrato usuario, CancellationToken cancellationToken = default)
    {
        try
        {
            var newUsuario = new Usuario(usuario.nome, usuario.email);

            _context.Add(newUsuario);
            await _context.SaveChangesAsync(cancellationToken);

            var newUsuarioRegistradoEvent = new UsuarioRegistradoEventContrato(newUsuario.id, newUsuario.Nome, newUsuario.Email);

            // mandar email
            await _notificacao.PublicarUsuarioRegistradoAsync(newUsuarioRegistradoEvent);

            return new RetornoBaseContrato(true, "Usuário cadastrado com sucesso.", newUsuario.id);
        }
        catch (Exception ex) 
        {
            return new RetornoBaseContrato(false, ex.Message);
        }
    }

    public async Task<RetornoObterUsuarioContrato?> ObterUsuariosAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var retorno = await _context.Usuarios
            .Where(u => u.id == id)
            .Select(u => new RetornoObterUsuarioContrato(
                    u.id,
                    u.Nome,
                    u.Email,
                    u.DataCriacao
                ))
            .FirstOrDefaultAsync(cancellationToken);

        return retorno;
    }
}
