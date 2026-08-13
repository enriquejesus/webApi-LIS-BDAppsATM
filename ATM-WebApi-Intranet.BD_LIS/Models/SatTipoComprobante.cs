using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoComprobante
{
    public int IdTipoComprobante { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? Tipo { get; set; }

    public string ValorMaximo { get; set; } = null!;

    public bool Activo { get; set; }
}
