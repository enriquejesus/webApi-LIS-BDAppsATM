using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoPrestamo
{
    public int IdTipoPrestamo { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public string? Descripcion { get; set; }

    public string? Periodo { get; set; }

    public string? MontoFijo { get; set; }

    public decimal? Monto { get; set; }

    public int? IdConcepto { get; set; }

    public int PrestamoLey { get; set; }

    public virtual RhoTipoAdeudo? IdTipoAdeudoNavigation { get; set; }

    public virtual ICollection<RhoPrestamo> RhoPrestamos { get; set; } = new List<RhoPrestamo>();
}
