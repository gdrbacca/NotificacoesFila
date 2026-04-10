using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dominio.Modelos;

public abstract class EntidadeBase
{
    public Guid id { get; private set; }
}
