using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalFalta
{
    public int IdPersonal { get; set; }

    public DateTime Fecha { get; set; }

    public int TipoFalta { get; set; }

    public int Puntaje { get; set; }

    public string Observaciones { get; set; } = null!;

    public decimal? Pago { get; set; }
}
