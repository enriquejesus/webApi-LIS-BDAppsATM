using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoLayout
{
    public int IdLayout { get; set; }

    public int IdBancosat { get; set; }

    public string NombreLayout { get; set; } = null!;

    public string? DescripcionLayout { get; set; }

    public int TipoExportacion { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<BancoConfigarchivo> BancoConfigarchivos { get; set; } = new List<BancoConfigarchivo>();

    public virtual BancoBancoBancosat IdBancosatNavigation { get; set; } = null!;
}
