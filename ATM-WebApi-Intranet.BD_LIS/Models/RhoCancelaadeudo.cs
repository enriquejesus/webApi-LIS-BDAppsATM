using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCancelaadeudo
{
    public int IdCancelacion { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdPersonal { get; set; }

    public string? Justificacion { get; set; }

    public decimal? Monto { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdArea { get; set; }

    public int? Estatus { get; set; }

    public virtual ICollection<RhoCancelaadeudosDet> RhoCancelaadeudosDets { get; set; } = new List<RhoCancelaadeudosDet>();
}
