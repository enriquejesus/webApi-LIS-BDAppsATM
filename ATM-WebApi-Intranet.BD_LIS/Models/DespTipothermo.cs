using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipothermo
{
    public int IdTipothermo { get; set; }

    public string Nombre { get; set; } = null!;

    public int? LitrosCapacidad { get; set; }

    public virtual ICollection<DespRemthermo> DespRemthermos { get; set; } = new List<DespRemthermo>();

    public virtual ICollection<DespRendimientothermo> DespRendimientothermos { get; set; } = new List<DespRendimientothermo>();
}
