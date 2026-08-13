using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasComprador
{
    public int IdGpocomprador { get; set; }

    public int IdArea { get; set; }

    public int Renglon { get; set; }

    public int? IdArticulo { get; set; }

    public int? IdFamilia { get; set; }

    public int? IdSubfamilia { get; set; }

    public string? IdInsumo { get; set; }

    public virtual ComprasGpocomprador IdGpocompradorNavigation { get; set; } = null!;
}
