using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VTipoGuium
{
    public int IdTipoGuia { get; set; }

    public int ClasificacionDoc { get; set; }

    public int TipoOrigen { get; set; }

    public int TipoDoc { get; set; }

    public string Descripcion { get; set; } = null!;
}
