using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoEspecializacionUnidad
{
    public int IdEspecializacionUnidad { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int? IdCategoriaEquipo { get; set; }

    public int? IdInformacionEje { get; set; }

    public int? IdCab { get; set; }

    public int? IdMotivoEnergia { get; set; }

    public int? IdHp { get; set; }

    public int? IdTipoTrans { get; set; }

    public int? IdTransVelocidadDelanteras { get; set; }

    public virtual MttoCab? IdCabNavigation { get; set; }

    public virtual MttoCategoriaEquipo? IdCategoriaEquipoNavigation { get; set; }

    public virtual MttoHp? IdHpNavigation { get; set; }

    public virtual MttoInformacionEje? IdInformacionEjeNavigation { get; set; }

    public virtual MttoMotivoEnergium? IdMotivoEnergiaNavigation { get; set; }

    public virtual MttoTipoTran? IdTipoTransNavigation { get; set; }

    public virtual MttoTransVelocidadDelantera? IdTransVelocidadDelanterasNavigation { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
