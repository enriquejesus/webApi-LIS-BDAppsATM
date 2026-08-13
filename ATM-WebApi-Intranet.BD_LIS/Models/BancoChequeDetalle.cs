using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoChequeDetalle
{
    public int IdCheque { get; set; }

    public int IdConsecutivo { get; set; }

    public int? IdConcepto { get; set; }

    public decimal MontoConcepto { get; set; }

    public string? Referencia { get; set; }

    public decimal? MontoSubtotal { get; set; }

    public decimal? MontoIva { get; set; }

    public decimal? MontoRetencion { get; set; }

    public decimal? MontoReth { get; set; }

    public int? Afectacion { get; set; }

    public string? Cuenta1 { get; set; }

    public string? Subcuenta1 { get; set; }

    public string? Aux1 { get; set; }

    public string? IdRegimenEnt { get; set; }

    public string? IdRegimenSal { get; set; }

    public string? Descripcion { get; set; }

    public int IdTipoDoc { get; set; }

    public int NaturalezaConcepto { get; set; }

    public int IdCuenta { get; set; }

    public int IdCentrocosto { get; set; }

    public string Centrocosto { get; set; } = null!;

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public int? IdPersonal { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? IdTipoperacion { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? TipoMonto { get; set; }

    public int? IdBasectrocosto { get; set; }

    public int? IdArea { get; set; }

    public virtual ICollection<BancoChequeDetalleCentrocosto> BancoChequeDetalleCentrocostos { get; set; } = new List<BancoChequeDetalleCentrocosto>();

    public virtual BancoChequeTransfdet? BancoChequeTransfdet { get; set; }

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual BancoCheque IdChequeNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;
}
