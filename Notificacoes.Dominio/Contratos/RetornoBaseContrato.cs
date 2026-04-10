using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Contratos;

public record RetornoBaseContrato(
    bool Sucesso,
    string MensagemErro,
    Guid? Id = null
);

