using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoOrdenModet
{
    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public string IdActividad { get; set; } = null!;

    public int IdPersonal { get; set; }

    public int Consecutivo { get; set; }

    public DateTime? FechaInicial { get; set; }

    public DateTime? FechaFinal { get; set; }

    public decimal Duracion { get; set; }

    public string DuracionDesc { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public string? IdComponente { get; set; }
}
