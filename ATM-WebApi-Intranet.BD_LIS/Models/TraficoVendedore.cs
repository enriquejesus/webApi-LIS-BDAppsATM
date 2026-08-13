using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoVendedore
{
    public int IdVendedor { get; set; }

    public string? NumVendedor { get; set; }

    public string Nombre { get; set; } = null!;

    public int Status { get; set; }

    public string? Email { get; set; }

    public decimal PorcComision { get; set; }

    public int? IdGrupo { get; set; }

    public virtual GrupoCorreo? IdGrupoNavigation { get; set; }

    public virtual ICollection<TraficoConvenio> TraficoConvenios { get; set; } = new List<TraficoConvenio>();
}
