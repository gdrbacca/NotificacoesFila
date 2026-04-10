using MassTransit;
using Notificacoes.Dominio.Contratos.Eventos;
using Notificacoes.Infra.Database.Contextos;
using Notificacoes.Worker.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Worker.Consumer;

public class UsuarioRegistradoSendMailConsumer : IConsumer<UsuarioRegistradoEventContrato>
{
    private readonly IEmailServico _emailServico;
    public UsuarioRegistradoSendMailConsumer(IEmailServico emailServico)
    { 
        _emailServico = emailServico;
    }

    // captura a mensagem e organiza as informações para enviar o email
    public async Task Consume(ConsumeContext<UsuarioRegistradoEventContrato> context)
    {
        var evt = context.Message;

        try
        {
            string assunto = "Bem-vindo ao Sistema!";
            string corpoEmail = $@"
                <h2>Olá {evt.Nome}!</h2>
                <p>Seu cadastro foi realizado com sucesso.</p>
                <p>Id: {evt.Id}</p>
                <br>
                <p>Atenciosamente,<br>Equipe Notificacoes Fila</p>
            ";

            await _emailServico.EnviarEmailAsync(evt.Email, evt.Nome, assunto, corpoEmail);

            Debug.WriteLine($"Email enviado para: {evt.Email} ");
            await Task.CompletedTask; // talvez tirar
        } catch(Exception ex)
        {
            Debug.WriteLine($"Erro ao enviar email: { ex.Message } ");
        }
    }
}

