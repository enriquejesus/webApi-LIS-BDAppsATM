using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AddendaDetalle
{
    public int IdAddenda { get; set; }

    public int Consecutivo { get; set; }

    public string Campo { get; set; } = null!;

    public virtual Addendum IdAddendaNavigation { get; set; } = null!;
}
