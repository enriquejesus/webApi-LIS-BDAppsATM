using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressUnidad
{
    public int IdMttoExpressUnidad { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int IdMttoExpress { get; set; }

    public DateTime Fecha { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdSuperviso { get; set; }

    public int IdArea { get; set; }

    public int? IdOperador { get; set; }

    public int? Kms { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOrden { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaUnidad { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual MttoExpress IdMttoExpressNavigation { get; set; } = null!;

    public virtual PersonalPersonal? IdOperadorNavigation { get; set; }

    public virtual PersonalPersonal IdSupervisoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<MttoExpressUnidadDetalle> MttoExpressUnidadDetalles { get; set; } = new List<MttoExpressUnidadDetalle>();

    public virtual ICollection<MttoExpressUnidadReporte> MttoExpressUnidadReportes { get; set; } = new List<MttoExpressUnidadReporte>();
}
