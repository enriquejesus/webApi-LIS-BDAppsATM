using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContClavescontable
{
    public int IdClave { get; set; }

    public int IdModulo { get; set; }

    public int IdDoc { get; set; }

    public int IdAccion { get; set; }

    public string Clave { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;
}
