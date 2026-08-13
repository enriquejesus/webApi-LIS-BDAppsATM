using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmMatriz
{
    public int IdFalta { get; set; }

    public int? IdDepto { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdOperador { get; set; }

    public int? IdAct { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Comentarios { get; set; }
}
