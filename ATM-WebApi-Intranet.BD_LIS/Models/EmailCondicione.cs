using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EmailCondicione
{
    public int IdEmailcondiciones { get; set; }

    public string SistOrigen { get; set; } = null!;

    public int IdCliente { get; set; }

    public string EmailTo { get; set; } = null!;

    public string EmailCc { get; set; } = null!;

    public string EmailBcc { get; set; } = null!;

    public int Activo { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
