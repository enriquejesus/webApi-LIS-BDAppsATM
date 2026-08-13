using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralVista
{
    public int IdTabla { get; set; }

    public string Nombre { get; set; } = null!;

    public string Definicion { get; set; } = null!;

    public virtual ICollection<GeneralVistasd> GeneralVistasds { get; set; } = new List<GeneralVistasd>();
}
