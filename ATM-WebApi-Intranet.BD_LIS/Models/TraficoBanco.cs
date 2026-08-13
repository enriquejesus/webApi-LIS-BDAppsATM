using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoBanco
{
    public int IdBanco { get; set; }

    public string DescripcionBanco { get; set; } = null!;

    public string? Sucursal { get; set; }

    public string? NumCta { get; set; }

    public string StatusBanco { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public DateTime? FechaApertura { get; set; }

    public int? DiaCorte { get; set; }

    public string? TipoCta { get; set; }

    public int? ConsecutivoCheque { get; set; }

    public decimal SaldoInicial { get; set; }

    public decimal SaldoConciliado { get; set; }

    public decimal SaldoActual { get; set; }

    public string? Funcionario { get; set; }

    public string? Telefono { get; set; }

    public string? NumChequera { get; set; }

    public string? NombreCorto { get; set; }

    public int? PlazoCuenta { get; set; }

    public decimal? InteresFijo { get; set; }

    public int? IdCtaclasif { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcta { get; set; }

    public string? Aux1 { get; set; }

    public int? IdAreacont { get; set; }

    public string? CuentaRegimen { get; set; }

    public DateTime? FechaConciliacion { get; set; }

    public int IdSucursalbanco { get; set; }

    public string? Titular { get; set; }

    public int? IdPolizareclasificacion { get; set; }

    public int? Consecutivo { get; set; }

    public int IdCuenta { get; set; }

    public string? LeyendaMoneda { get; set; }

    public int IdCompania { get; set; }

    public string NumPlazaBco { get; set; } = null!;

    public int? IdInstitucionBancaria { get; set; }

    public int? NumOrden { get; set; }

    public string? Leyenda { get; set; }

    public string? NumCtaSat { get; set; }

    public bool CuentaDefault { get; set; }

    public string? CtaSap { get; set; }

    public bool? PagoProveedores { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual ICollection<BancoChequeTransfdet> BancoChequeTransfdets { get; set; } = new List<BancoChequeTransfdet>();

    public virtual ICollection<BancoCheque> BancoCheques { get; set; } = new List<BancoCheque>();

    public virtual ICollection<ContCtasbancaria> ContCtasbancaria { get; set; } = new List<ContCtasbancaria>();

    public virtual ICollection<GeneralTipocambio> GeneralTipocambios { get; set; } = new List<GeneralTipocambio>();

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual BancoBancoBancosat? IdInstitucionBancariaNavigation { get; set; }

    public virtual BancoSucursalbanco IdSucursalbancoNavigation { get; set; } = null!;

    public virtual ICollection<RhoSolicitudPago> RhoSolicitudPagos { get; set; } = new List<RhoSolicitudPago>();
}
