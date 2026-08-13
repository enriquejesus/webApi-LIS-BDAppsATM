using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralMensajesValidaciones40
{
    public int IdMensaje { get; set; }

    public int FolioMensaje { get; set; }

    public string ProcesoValidacion { get; set; } = null!;

    public string CampoValidacion { get; set; } = null!;

    public string MensajeValidacion { get; set; } = null!;

    public string EstatusValidacion { get; set; } = null!;

    public int Opcional { get; set; }
}
