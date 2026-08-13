using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespConvenioOptimo
{
    public int IdArea { get; set; }

    public int IdCliente { get; set; }

    public int TipoOperacion { get; set; }

    public int NoConvenio { get; set; }
}
