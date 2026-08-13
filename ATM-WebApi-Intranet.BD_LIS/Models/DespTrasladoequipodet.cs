using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTrasladoequipodet
{
    public int IdConsecutivo { get; set; }

    public int IdTraslado { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string? IdLinearem { get; set; }

    public virtual DespTrasladoequipo IdTrasladoNavigation { get; set; } = null!;
}
