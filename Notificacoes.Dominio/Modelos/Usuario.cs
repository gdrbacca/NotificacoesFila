using Notificacoes.Dominio.Interfaces;
using Shared.Dominio.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Dominio.Modelos;

public class Usuario: EntidadeBase, IDataCriacao
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }

    protected Usuario() { }

    public Usuario(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }
}
