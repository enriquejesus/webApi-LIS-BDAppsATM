using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCancelaadeudosDet
{
    public int IdCancelacion { get; set; }

    public int IdRenglon { get; set; }

    public int? TipoDoc { get; set; }

    public int? IdAreaadeudo { get; set; }

    public int? IdAdeudo { get; set; }

    public string? Descripcion { get; set; }

    public decimal? MontoAdeudo { get; set; }

    public decimal? MontoCancelado { get; set; }

    public int? IdConcepto { get; set; }

    public DateTime? Fecha { get; set; }

    public bool? IsPorcentaje { get; set; }

    public virtual RhoCancelaadeudo IdCancelacionNavigation { get; set; } = null!;
}
