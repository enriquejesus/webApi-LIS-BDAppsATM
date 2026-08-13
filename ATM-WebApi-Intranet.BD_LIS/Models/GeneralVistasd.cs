using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralVistasd
{
    public int IdTabla { get; set; }

    public int IdCampo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Definicion { get; set; } = null!;

    public virtual GeneralVista IdTablaNavigation { get; set; } = null!;
}
