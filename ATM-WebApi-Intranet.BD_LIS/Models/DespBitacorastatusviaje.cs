using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespBitacorastatusviaje
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdStatusviaje { get; set; }

    public DateTime FIniStatus { get; set; }

    public DateTime? FFinStatus { get; set; }

    public string Observaciones { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string ObservacionesDemora { get; set; } = null!;

    public virtual DespStatusviaje IdStatusviajeNavigation { get; set; } = null!;

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
