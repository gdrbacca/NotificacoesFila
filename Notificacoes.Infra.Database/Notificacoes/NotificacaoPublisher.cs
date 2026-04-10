using MassTransit;
using Notificacoes.Dominio.Contratos;
using Notificacoes.Dominio.Contratos.Eventos;
using Notificacoes.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Infra.Database.Notificacoes;

public class NotificacaoPublisher : INotificacaoPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public NotificacaoPublisher(IPublishEndpoint publishEndPoint)
    {
        _publishEndpoint = publishEndPoint;
    }
    public async Task PublicarUsuarioRegistradoAsync(UsuarioRegistradoEventContrato usuarioRegistrado)
    {
        await _publishEndpoint.Publish(usuarioRegistrado);
    }
}
