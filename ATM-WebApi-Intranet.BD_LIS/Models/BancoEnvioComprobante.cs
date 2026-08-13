using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoEnvioComprobante
{
    public int IdEnvio { get; set; }

    public int IdTipoCompro { get; set; }

    public int IdProveedor { get; set; }

    public string? NombreProveedor { get; set; }

    public string NumCuenta { get; set; } = null!;

    public decimal Importe { get; set; }

    public DateTime? FechaDeposito { get; set; }

    public int IdCheque { get; set; }

    public bool StatusEnvio { get; set; }

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual BancoTipoComprobante IdTipoComproNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
