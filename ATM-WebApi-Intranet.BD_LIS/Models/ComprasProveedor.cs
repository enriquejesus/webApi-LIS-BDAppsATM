using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasProveedor
{
    public int IdProveedor { get; set; }

    public string? Nombre { get; set; }

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Fax1 { get; set; }

    public string? Calle { get; set; }

    public string? Interior { get; set; }

    public string? Exterior { get; set; }

    public string? Colonia { get; set; }

    public string? Localidad { get; set; }

    public string? IdCedFiscal { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public string? Rfc { get; set; }

    public int? Plazo { get; set; }

    public string? Flete { get; set; }

    public string? Contacto { get; set; }

    public int? Cp { get; set; }

    public int? Tipo { get; set; }

    public string? RazonSocial { get; set; }

    public string? TipoGeo { get; set; }

    public int? Descuento { get; set; }

    public int? RanqPostventa { get; set; }

    public string? StatusProv { get; set; }

    public DateTime? FechaStatus { get; set; }

    public int? TipoInsumo { get; set; }

    public decimal? LimiteCredito { get; set; }

    public DateTime FAlta { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdTipoPago { get; set; }

    public int? IdTipoprov { get; set; }

    public int? IdGrupoprov { get; set; }

    public int? IdSubgrupoprov { get; set; }

    public string? Telefono3 { get; set; }

    public string? Fax2 { get; set; }

    public string? Web { get; set; }

    public string? EMail { get; set; }

    public string? NoFoliocedula { get; set; }

    public DateTime? FUltimaCompra { get; set; }

    public string? Observaciones { get; set; }

    public int TipoServicio { get; set; }

    public int? IdPais { get; set; }

    public int IdCompania { get; set; }

    public string? EMail2 { get; set; }

    public string? EMail3 { get; set; }

    public decimal? EvaluacionProv { get; set; }

    public bool EsRetencionResico { get; set; }

    public int Critico { get; set; }

    public string? ProdServ { get; set; }

    public string? PermisoProveedor { get; set; }

    public virtual ICollection<AlmacenRegEvalProveedor> AlmacenRegEvalProveedors { get; set; } = new List<AlmacenRegEvalProveedor>();

    public virtual ICollection<ComprasProvcium> ComprasProvcia { get; set; } = new List<ComprasProvcium>();

    public virtual ICollection<ComprasProvlocalidad> ComprasProvlocalidads { get; set; } = new List<ComprasProvlocalidad>();

    public virtual GeneralPai? IdPaisNavigation { get; set; }

    public virtual ICollection<LlantasRenovado> LlantasRenovados { get; set; } = new List<LlantasRenovado>();
}
