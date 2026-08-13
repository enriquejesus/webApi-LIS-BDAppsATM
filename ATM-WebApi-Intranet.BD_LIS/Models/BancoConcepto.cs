using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoConcepto
{
    public int IdConcepto { get; set; }

    public string Concepto { get; set; } = null!;

    public string Subcpto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Beneficiario { get; set; }

    public string? Tipo { get; set; }

    public string? CveBanco { get; set; }

    public decimal? PorcImpuesto { get; set; }

    public int? DiasTransito { get; set; }

    public int? IdGrupo { get; set; }

    public string? Status { get; set; }

    public bool? ValidaDuplicados { get; set; }

    public bool AfectaCostoxkm { get; set; }

    public virtual ICollection<BancoCheque> BancoCheques { get; set; } = new List<BancoCheque>();

    public virtual ICollection<BancoMovimiento> BancoMovimientos { get; set; } = new List<BancoMovimiento>();

    public virtual ICollection<BancoReclasificacionGtoDet> BancoReclasificacionGtoDets { get; set; } = new List<BancoReclasificacionGtoDet>();

    public virtual ICollection<BancoTransferencium> BancoTransferenciumIdConceptoDesNavigations { get; set; } = new List<BancoTransferencium>();

    public virtual ICollection<BancoTransferencium> BancoTransferenciumIdConceptoOriNavigations { get; set; } = new List<BancoTransferencium>();

    public virtual ICollection<CAsientosGtosv> CAsientosGtosvs { get; set; } = new List<CAsientosGtosv>();

    public virtual ICollection<CReposicionDoc> CReposicionDocs { get; set; } = new List<CReposicionDoc>();

    public virtual ICollection<ContConceptobanco> ContConceptobancos { get; set; } = new List<ContConceptobanco>();
}
