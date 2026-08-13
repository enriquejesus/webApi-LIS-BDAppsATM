using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividadextra
{
    public int IdActividadextra { get; set; }

    public int IdPersonal { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Duracion { get; set; }
}
