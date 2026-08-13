using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsRemiDestiCliente
{
    public int IdConsecutivo { get; set; }

    public int IdCliente { get; set; }

    public int IdRemitenteDestinatario { get; set; }

    public virtual ConsCliente IdClienteNavigation { get; set; } = null!;

    public virtual ConsCliente IdRemitenteDestinatarioNavigation { get; set; } = null!;
}
