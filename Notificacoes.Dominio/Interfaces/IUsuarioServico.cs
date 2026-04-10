using Notificacoes.Dominio.Contratos;
using Notificacoes.Dominio.Contratos.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Interfaces;

public interface IUsuarioServico
{
    Task<RetornoBaseContrato> CadastrarUsuarioAsync(CriarUsuarioContrato usuario, CancellationToken cancellationToken = default);

    Task<RetornoObterUsuarioContrato?> ObterUsuariosAsync(Guid id, CancellationToken cancellationToken = default);
}
