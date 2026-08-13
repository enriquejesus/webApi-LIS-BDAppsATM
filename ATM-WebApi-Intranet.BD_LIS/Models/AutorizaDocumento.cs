using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AutorizaDocumento
{
    public int Id { get; set; }

    public int? Consecutivo { get; set; }

    public int? Activo { get; set; }
}
