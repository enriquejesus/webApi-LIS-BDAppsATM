using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPlancarreraPersonal
{
    public int IdPlanPersonal { get; set; }

    public int IdPersonal { get; set; }

    public int IdCategoria { get; set; }

    public int IdPlan { get; set; }

    public int IdNivel { get; set; }

    public int IdCurso { get; set; }

    public int IdContratacion { get; set; }

    public byte Resultado { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime? FechaVenceal { get; set; }

    public int IdEstatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;

    public virtual RhoCurso IdCursoNavigation { get; set; } = null!;

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual RhoPlancarreraNivele IdNivelNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoPlancarrera IdPlanNavigation { get; set; } = null!;
}
