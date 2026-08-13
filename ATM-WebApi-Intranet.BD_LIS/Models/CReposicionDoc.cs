using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionDoc
{
    public int IdReposicion { get; set; }

    public int? TipoReposicion { get; set; }

    public int? NumReposicion { get; set; }

    public int? IdAreaDoc { get; set; }

    public int? IdCuenta { get; set; }

    public int? NoAnticipo { get; set; }

    public int? NoViaje { get; set; }

    public int? IdDestino { get; set; }

    public int? IdOperador { get; set; }

    public int? NoLiquidacion { get; set; }

    public int IdRenReposicion { get; set; }

    public int? OrigenRecurso { get; set; }

    public int? IdCaja { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? CantidadDebe { get; set; }

    public decimal? CantidadHaber { get; set; }

    public string? Observaciones { get; set; }

    public string? NoPoliza { get; set; }

    public string? Debe { get; set; }

    public string? Haber { get; set; }

    public string? Descripcion { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? Idcr7 { get; set; }

    public string? Idcr8 { get; set; }

    public string? Grupos { get; set; }

    public string? StatusReposicion { get; set; }

    public string? IdIngreso { get; set; }

    public int? TipoRecuperacion { get; set; }

    public string? NumPoliza { get; set; }

    public DateTime? FechaMov { get; set; }

    public int? IdConceptoregimen { get; set; }

    public int? IdPagare { get; set; }

    public string? NumFactura { get; set; }

    public int? IdProveedor { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public string? NumComp { get; set; }

    public int? IdConcepto { get; set; }

    public int IdTipoMoneda { get; set; }

    public int? IdPolizaReposicion { get; set; }

    public int? IdPrestamo { get; set; }

    public int? IdSolicitudPago { get; set; }

    public bool PolizaPagada { get; set; }

    public int IdOrigenDescuento { get; set; }

    public virtual ICollection<CReposicionArqueoNomina> CReposicionArqueoNominas { get; set; } = new List<CReposicionArqueoNomina>();

    public virtual ICollection<CValesNomina> CValesNominas { get; set; } = new List<CValesNomina>();

    public virtual CCaja? IdCajaNavigation { get; set; }

    public virtual BancoConcepto? IdConceptoNavigation { get; set; }

    public virtual CConceptoregiman? IdConceptoregimenNavigation { get; set; }

    public virtual CReposicionOrigenDescuento IdOrigenDescuentoNavigation { get; set; } = null!;

    public virtual CReposicionCaja IdReposicionNavigation { get; set; } = null!;
}
