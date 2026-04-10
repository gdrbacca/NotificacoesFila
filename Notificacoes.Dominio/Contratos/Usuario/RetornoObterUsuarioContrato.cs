using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Contratos.Usuario;

public record RetornoObterUsuarioContrato(Guid id, string nome, string email, DateTime dataCriacao);