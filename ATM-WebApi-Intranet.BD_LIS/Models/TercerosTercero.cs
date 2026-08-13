using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTercero
{
    public string? NumTercero { get; set; }

    public int IdTercero { get; set; }

    public string Nombre { get; set; } = null!;

    public string Alias { get; set; } = null!;

    public string Rfc { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Telefono1 { get; set; } = null!;

    public string? Telefono2 { get; set; }

    public string? Fax { get; set; }

    public string? Cta { get; set; }

    public string? Scta { get; set; }

    public int? DiasCredito { get; set; }

    public decimal Comision { get; set; }

    public decimal FctorIva { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdIngreso { get; set; }

    public decimal FctorRetencion { get; set; }

    public int CondicionPago { get; set; }

    public int IdIva { get; set; }

    public int Personafisica { get; set; }

    public int IdRetencion { get; set; }

    public int FactorRetencion { get; set; }

    public int TipoPersona { get; set; }

    public int? RespetarTipoMoneda { get; set; }

    public string? NumregidtribTercero { get; set; }

    public int IdPaisTercero { get; set; }

    public string? NoIntTercero { get; set; }

    public string? NoExtTercero { get; set; }

    public int? IdColoniaTercero { get; set; }

    public int? IdLocalidadTercero { get; set; }

    public int? IdMunicipioTercero { get; set; }

    public int? IdGenestadoTercero { get; set; }

    public string? CalleTercero { get; set; }

    public string? ReferenciaTercero { get; set; }

    public string? CpTercero { get; set; }

    public string? ColoniaTercero { get; set; }

    public bool? EsRetencionResico { get; set; }

    public virtual SatColonia? IdColoniaTerceroNavigation { get; set; }

    public virtual GeneralEstado? IdGenestadoTerceroNavigation { get; set; }

    public virtual SatLocalidad? IdLocalidadTerceroNavigation { get; set; }

    public virtual SatMunicipio? IdMunicipioTerceroNavigation { get; set; }

    public virtual GeneralPai IdPaisTerceroNavigation { get; set; } = null!;

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<TercerosCartaPago> TercerosCartaPagos { get; set; } = new List<TercerosCartaPago>();

    public virtual ICollection<TercerosFaltante> TercerosFaltantes { get; set; } = new List<TercerosFaltante>();

    public virtual ICollection<TercerosOperadore> TercerosOperadores { get; set; } = new List<TercerosOperadore>();

    public virtual ICollection<TercerosRentacontrato> TercerosRentacontratos { get; set; } = new List<TercerosRentacontrato>();

    public virtual ICollection<TercerosRentadoc> TercerosRentadocs { get; set; } = new List<TercerosRentadoc>();

    public virtual ICollection<TercerosSolicitudCheque> TercerosSolicitudCheques { get; set; } = new List<TercerosSolicitudCheque>();

    public virtual ICollection<TraficoGuiaOtroPermisionario> TraficoGuiaOtroPermisionarios { get; set; } = new List<TraficoGuiaOtroPermisionario>();
}
