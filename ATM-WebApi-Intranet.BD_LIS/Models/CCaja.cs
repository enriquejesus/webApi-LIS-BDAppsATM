using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CCaja
{
    public int IdCaja { get; set; }

    public string IdUsuario { get; set; } = null!;

    public decimal MontoCaja { get; set; }

    public string Activa { get; set; } = null!;

    public string? DescripcionCaja { get; set; }

    public int IdArea { get; set; }

    public decimal MontoMinimo { get; set; }

    public DateTime FIniActv { get; set; }

    public decimal? MontoTransferencia { get; set; }

    public decimal? MontoExtra { get; set; }

    public decimal? MontoTransPagado { get; set; }

    public decimal? MontoExtraPagado { get; set; }

    public decimal? MontoCajaPagado { get; set; }

    public decimal? MontoCajaTransferido { get; set; }

    public string? Tesoreria { get; set; }

    public int? Periodo { get; set; }

    public string? IdUsuarioSolcheque { get; set; }

    public int? IdConceptobancos { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public int? IdEstructuraCuenta { get; set; }

    public string? Descripcion { get; set; }

    public int IdAreapagobanco { get; set; }

    public int? AcusesSaldo { get; set; }

    public int IdCuenta { get; set; }

    public int? IdConceptoTransferencia { get; set; }

    public int IdCompania { get; set; }

    public string? Dni { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IntegrarAcuse { get; set; }

    public int? IntegrarAcuseEditable { get; set; }

    public int EditarRenglonesReposicion { get; set; }

    public int PagarAnticipos { get; set; }

    public int PagarLiquidaciones { get; set; }

    public int PagarCxp { get; set; }

    public int PagarPrestamos { get; set; }

    public int PagarSolpago { get; set; }

    public int PagarReposicion { get; set; }

    public int PagarVarios { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int AcuseAnticipos { get; set; }

    public int AcuseLiquidaciones { get; set; }

    public int AcuseVarios { get; set; }

    public int ValeProvisional { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual ICollection<CAcuseRecibo> CAcuseRecibos { get; set; } = new List<CAcuseRecibo>();

    public virtual ICollection<CAsientosGtosv> CAsientosGtosvs { get; set; } = new List<CAsientosGtosv>();

    public virtual CParametro? CParametro { get; set; }

    public virtual ICollection<CRelacionadosDoc> CRelacionadosDocs { get; set; } = new List<CRelacionadosDoc>();

    public virtual ICollection<CReposicionCaja> CReposicionCajas { get; set; } = new List<CReposicionCaja>();

    public virtual ICollection<CReposicionDoc> CReposicionDocs { get; set; } = new List<CReposicionDoc>();

    public virtual ICollection<CReposicionPoliza> CReposicionPolizas { get; set; } = new List<CReposicionPoliza>();

    public virtual ICollection<CValeProvisional> CValeProvisionals { get; set; } = new List<CValeProvisional>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreapagobancoNavigation { get; set; } = null!;

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;
}
