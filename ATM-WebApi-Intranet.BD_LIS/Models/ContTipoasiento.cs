using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContTipoasiento
{
    public int IdTipoasiento { get; set; }

    public string? Nombre { get; set; }

    public int IdAccion { get; set; }

    public virtual ICollection<ContConceptoCxP> ContConceptoCxPs { get; set; } = new List<ContConceptoCxP>();

    public virtual ICollection<ContConceptobanco> ContConceptobancos { get; set; } = new List<ContConceptobanco>();

    public virtual ICollection<ContConceptoing> ContConceptoings { get; set; } = new List<ContConceptoing>();

    public virtual ICollection<ContConceptoliq> ContConceptoliqs { get; set; } = new List<ContConceptoliq>();

    public virtual ICollection<ContCtasbancaria> ContCtasbancaria { get; set; } = new List<ContCtasbancaria>();

    public virtual ICollection<ContCtasdefault> ContCtasdefaults { get; set; } = new List<ContCtasdefault>();

    public virtual ICollection<ContCtasiva> ContCtasivas { get; set; } = new List<ContCtasiva>();

    public virtual ICollection<ContCtasretencione> ContCtasretenciones { get; set; } = new List<ContCtasretencione>();

    public virtual ICollection<ContProcesoAsiento> ContProcesoAsientos { get; set; } = new List<ContProcesoAsiento>();

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();
}
