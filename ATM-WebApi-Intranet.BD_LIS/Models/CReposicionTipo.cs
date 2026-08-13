using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionTipo
{
    public int IdReposicionTipo { get; set; }

    public string? DescripcionTipo { get; set; }

    public virtual ICollection<CReposicionPoliza> CReposicionPolizas { get; set; } = new List<CReposicionPoliza>();
}
