using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRepoper
{
    public int IdArea { get; set; }

    public string? IdUnidad { get; set; }

    public int IdFolio { get; set; }

    public int IdOperador { get; set; }

    public string? Descripcion { get; set; }

    public int? IdOrden { get; set; }

    public int? IdAreaorden { get; set; }

    public int Estado { get; set; }

    public DateTime Fecha { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaEdoDoc { get; set; }

    public int? Atendida { get; set; }

    public int IdArticulo { get; set; }

    public int IdFamilia { get; set; }

    public string? MotivoCancelacion { get; set; }

    public int AreaDepto { get; set; }

    public int IdDepto { get; set; }

    public int IdReporto { get; set; }

    public int? IdMultiEmpresaUnidad { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdReportoNavigation { get; set; } = null!;

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }

    public virtual ICollection<MttoExpressUnidadReporte> MttoExpressUnidadReportes { get; set; } = new List<MttoExpressUnidadReporte>();

    public virtual MttoOrden? MttoOrden { get; set; }

    public virtual ICollection<MttoRecepcion> IdRecepcions { get; set; } = new List<MttoRecepcion>();
}
