using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Worker.Interfaces;

public interface IEmailServico
{
    Task EnviarEmailAsync(string destinatario, string nomeDestinatario, string assunto, string corpoHtml);
}
