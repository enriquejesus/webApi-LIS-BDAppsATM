using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoDepositosegmentadoDet
{
    public int IdDepositosegmentado { get; set; }

    public int Renglon { get; set; }

    public int? IdConcepto { get; set; }

    public decimal? MontoImporte { get; set; }

    public int? Aplicacion { get; set; }

    public int? IdConceptobancos { get; set; }

    public int? IdSolcheque { get; set; }

    public string? Observaciones { get; set; }

    public string? NumSolcheque { get; set; }

    public int? IdCliente { get; set; }

    public decimal MontoComisionSegmentacion { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual BancoDepositosegmentado IdDepositosegmentadoNavigation { get; set; } = null!;
}
