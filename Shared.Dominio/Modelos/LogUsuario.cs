using Shared.Dominio.Interfaces;
using Shared.Dominio.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Worker.Modelos;

public class LogUsuario : EntidadeBase, IDataEmailEnviado
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataEmailEnviado { get; set; }

    public Guid IdUsuario { get; set; }

    protected LogUsuario() { }

    public LogUsuario(string nome, string email, Guid idUsuario)
    {
        Nome = nome;
        Email = email;
        IdUsuario = idUsuario;
    }
}
