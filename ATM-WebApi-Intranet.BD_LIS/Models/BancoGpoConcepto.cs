using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoGpoConcepto
{
    public int IdGrupo { get; set; }

    public int IdGpoPadre { get; set; }

    public int NivelGrupo { get; set; }

    public string? Descripcion { get; set; }

    public int? Orden { get; set; }

    public string NumGpoConcepto { get; set; } = null!;

    public int? IdGpoRaiz { get; set; }

    public string? Afectacion { get; set; }
}
