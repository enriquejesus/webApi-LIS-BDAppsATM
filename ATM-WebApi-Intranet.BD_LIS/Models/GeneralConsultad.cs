using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralConsultad
{
    public int IdConsulta { get; set; }

    public int IdTabla { get; set; }

    public int IdCampo { get; set; }

    public int Posicion { get; set; }

    public virtual GeneralConsultum IdConsultaNavigation { get; set; } = null!;
}
