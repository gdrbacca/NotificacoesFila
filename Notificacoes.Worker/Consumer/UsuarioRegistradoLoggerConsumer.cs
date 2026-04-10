using MassTransit;
using Notificacoes.Dominio.Contratos.Eventos;
using Notificacoes.Infra.Database.Contextos;
using Notificacoes.Worker.Modelos;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Worker.Consumer;

public class UsuarioRegistradoLoggerConsumer : IConsumer<UsuarioRegistradoEventContrato>
{
    private readonly AppDbContext _context; // opcional: atualizar status
    public UsuarioRegistradoLoggerConsumer(AppDbContext context)
    {
        _context = context;
    }
    public async Task Consume(ConsumeContext<UsuarioRegistradoEventContrato> context)
    {
        var message = context.Message;

        var logUsuario = new LogUsuario(message.Nome, message.Email, message.Id);

        _context.LogUsuarios.Add(logUsuario);
        await _context.SaveChangesAsync();

        Debug.WriteLine($"[LOG] Usuário registrado: {message.Nome} ({message.Email})");

        await Task.CompletedTask;
    }
}
