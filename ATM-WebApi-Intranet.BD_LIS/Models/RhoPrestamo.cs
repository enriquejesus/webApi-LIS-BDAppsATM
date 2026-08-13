using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPrestamo
{
    public int IdPrestamo { get; set; }

    public string NumPrestamo { get; set; } = null!;

    public int IdArea { get; set; }

    public DateTime? FechaPrestamo { get; set; }

    public string? StatusPrestamo { get; set; }

    public int IdPersonal { get; set; }

    public string? ObservacionesPrestamo { get; set; }

    public int? IdTipoPrestamo { get; set; }

    public string? TipoDescuento { get; set; }

    public string? Periodo { get; set; }

    public decimal MontoDescuento { get; set; }

    public decimal MontoPrestamo { get; set; }

    public decimal MontoSaldo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Origen { get; set; }

    public int Pagar { get; set; }

    public int ModuloPago { get; set; }

    public int? IdPago { get; set; }

    public int? IdConcepto { get; set; }

    public string IdModifico { get; set; } = null!;

    public string? FechaModifico { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoTipoPrestamo? IdTipoPrestamoNavigation { get; set; }
}
