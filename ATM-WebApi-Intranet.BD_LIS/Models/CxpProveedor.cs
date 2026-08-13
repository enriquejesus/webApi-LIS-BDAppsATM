using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedor
{
    public int IdProveedor { get; set; }

    public string NumProveedor { get; set; } = null!;

    public string NombreProveedor { get; set; } = null!;

    public string? RazonSocial { get; set; }

    public string ModuloOrigen { get; set; } = null!;

    public int? IdprovRef { get; set; }

    public string? StatusProv { get; set; }

    public DateTime? FechaStatus { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string? DesctoProntopago { get; set; }

    public int? Diascredito { get; set; }

    public int? IdConcepto { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Direccion { get; set; }

    public string? Rfc { get; set; }

    public string? TipoBeneficiario { get; set; }

    public string? NoClabe { get; set; }

    public string Tipo { get; set; } = null!;

    public int IdCompania { get; set; }

    public string? TipoProveedor { get; set; }

    public string? ViewDiot { get; set; }

    public int IdArea { get; set; }

    public int? Calificacion { get; set; }

    public byte[]? ProveedorLogo { get; set; }

    public int PortalMultiple { get; set; }

    public int AplicaEval { get; set; }

    public int Critico { get; set; }

    public string? Contacto { get; set; }

    public string? ProdServ { get; set; }

    public bool? ProveedoresVarios { get; set; }

    public int? IdTipoOperacion { get; set; }

    public int? IdGrupoInformacion { get; set; }

    public int? IdClasificacionDiot { get; set; }

    public virtual ICollection<BancoCuentabeneficiarioProveedor> BancoCuentabeneficiarioProveedors { get; set; } = new List<BancoCuentabeneficiarioProveedor>();

    public virtual ICollection<BancoEnvioComprobante> BancoEnvioComprobantes { get; set; } = new List<BancoEnvioComprobante>();

    public virtual ICollection<CxpAnticipo> CxpAnticipos { get; set; } = new List<CxpAnticipo>();

    public virtual ICollection<CxpDesctoprontopago> CxpDesctoprontopagos { get; set; } = new List<CxpDesctoprontopago>();

    public virtual ICollection<CxpNcargopendiente> CxpNcargopendientes { get; set; } = new List<CxpNcargopendiente>();

    public virtual ICollection<CxpNotificacionDestinatario> CxpNotificacionDestinatarios { get; set; } = new List<CxpNotificacionDestinatario>();

    public virtual ICollection<CxpProveedorDepto> CxpProveedorDeptos { get; set; } = new List<CxpProveedorDepto>();

    public virtual ICollection<CxpProveedorEmail> CxpProveedorEmails { get; set; } = new List<CxpProveedorEmail>();

    public virtual ICollection<CxpProveedorExpediente> CxpProveedorExpedientes { get; set; } = new List<CxpProveedorExpediente>();

    public virtual ICollection<CxpProveedorUsuario> CxpProveedorUsuarios { get; set; } = new List<CxpProveedorUsuario>();

    public virtual ICollection<CxpRecepfact> CxpRecepfacts { get; set; } = new List<CxpRecepfact>();

    public virtual ICollection<CxpSolcheque> CxpSolcheques { get; set; } = new List<CxpSolcheque>();

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoConciliacionVale> TraficoConciliacionVales { get; set; } = new List<TraficoConciliacionVale>();
}
