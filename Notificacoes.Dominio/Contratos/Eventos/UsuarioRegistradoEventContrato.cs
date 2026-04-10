using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Contratos.Eventos;

public record UsuarioRegistradoEventContrato(
    Guid Id, 
    string Nome, 
    string Email);