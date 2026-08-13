using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupIndicador
{
    public int IdIndicador { get; set; }

    public int? IdGrupoInd { get; set; }

    public int? IdResponsable { get; set; }

    public int? IdSbgrupoInd { get; set; }

    public int? IdGruporaizInd { get; set; }

    public string Descripcion { get; set; } = null!;

    public int Nivel { get; set; }

    public int? TipoIndicador { get; set; }

    public int? IdEstructuraCuenta { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public int IdIndicadorPredecesor { get; set; }

    public int? TipoPlantilla { get; set; }

    public int? NivelRelacionunidad { get; set; }

    public int? RelacionContable { get; set; }

    public virtual PresupGpoIndicador? IdGrupoIndNavigation { get; set; }

    public virtual PresupGrupo? IdResponsableNavigation { get; set; }

    public virtual ICollection<PresupGastosSector> PresupGastosSectors { get; set; } = new List<PresupGastosSector>();

    public virtual ICollection<PresupIngresosSector> PresupIngresosSectors { get; set; } = new List<PresupIngresosSector>();

    public virtual ICollection<PresupLlenadoDet> PresupLlenadoDets { get; set; } = new List<PresupLlenadoDet>();

    public virtual ICollection<TraficoSubsector> TraficoSubsectorIdIndkmscargadoNavigations { get; set; } = new List<TraficoSubsector>();

    public virtual ICollection<TraficoSubsector> TraficoSubsectorIdIndkmsvacioNavigations { get; set; } = new List<TraficoSubsector>();

    public virtual ICollection<TraficoSubsector> TraficoSubsectorIdIndtoneladasNavigations { get; set; } = new List<TraficoSubsector>();
}
