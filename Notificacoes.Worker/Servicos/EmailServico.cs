using MailKit.Net.Smtp;
using MimeKit;
using Notificacoes.Worker.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Worker.Servicos;

public class EmailServico : IEmailServico
{
    private readonly IConfiguration _configuration;

    public EmailServico(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public async Task EnviarEmailAsync(string destinatario, string nomeDestinatario, string assunto, string corpoHtml)
    {
        // monta o email
        var email = new MimeMessage();

        email.From.Add(new MailboxAddress("Notificações Fila", _configuration["EmailSettings:FromEmail"]!));
        email.To.Add(new MailboxAddress(nomeDestinatario, destinatario));
        email.Subject = assunto;

        var body = new BodyBuilder { HtmlBody = corpoHtml };
        email.Body = body.ToMessageBody();

        //envia o email

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpServer"],
            int.Parse(_configuration["EmailSettings:Port"]!),
            MailKit.Security.SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:Username"],
            _configuration["EmailSettings:Password"]);

        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);

        // Debug.WriteLine($"Email enviado para {destinatario}");
    }
}
