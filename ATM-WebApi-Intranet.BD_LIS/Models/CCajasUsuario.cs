using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CCajasUsuario
{
    public int IdRenglon { get; set; }

    public int IdCaja { get; set; }

    public string IdUsuario { get; set; } = null!;

    public bool PagarAnticipos { get; set; }

    public bool PagarLiquidaciones { get; set; }

    public bool PagarCxp { get; set; }

    public bool PagarPrestamos { get; set; }

    public bool PagarSolpago { get; set; }

    public bool PagarReposicion { get; set; }

    public bool PagarVarios { get; set; }

    public bool AcuseAnticipos { get; set; }

    public bool AcuseLiquidaciones { get; set; }

    public bool AcuseVarios { get; set; }

    public bool ValeProvisional { get; set; }

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
