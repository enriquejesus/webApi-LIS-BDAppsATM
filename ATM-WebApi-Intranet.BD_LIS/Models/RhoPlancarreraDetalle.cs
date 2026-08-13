using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPlancarreraDetalle
{
    public int IdPlandet { get; set; }

    public int IdPlan { get; set; }

    public int IdNivel { get; set; }

    public int IdCurso { get; set; }

    public virtual RhoCurso IdCursoNavigation { get; set; } = null!;

    public virtual RhoPlancarreraNivele IdNivelNavigation { get; set; } = null!;

    public virtual RhoPlancarrera IdPlanNavigation { get; set; } = null!;
}
