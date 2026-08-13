using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionOrigenDescuento
{
    public int IdOrigenDescuento { get; set; }

    public string? DescOrigenDescuento { get; set; }

    public virtual ICollection<CReposicionDoc> CReposicionDocs { get; set; } = new List<CReposicionDoc>();
}
