using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralNivel4
{
    public int IdNivel4 { get; set; }

    public int IdNivel1 { get; set; }

    public int IdNivel2 { get; set; }

    public int IdRazon { get; set; }

    public string Nombrecorto { get; set; } = null!;

    public string Nombrelargo { get; set; } = null!;

    public virtual ICollection<GeneralArea> GeneralAreas { get; set; } = new List<GeneralArea>();

    public virtual ICollection<GeneralNivel5> GeneralNivel5s { get; set; } = new List<GeneralNivel5>();

    public virtual ICollection<GeneralNivel6> GeneralNivel6s { get; set; } = new List<GeneralNivel6>();

    public virtual ICollection<GeneralNivelesArea> GeneralNivelesAreas { get; set; } = new List<GeneralNivelesArea>();

    public virtual GeneralNivel1 IdNivel1Navigation { get; set; } = null!;

    public virtual GeneralNivel2 IdNivel2Navigation { get; set; } = null!;

    public virtual ComprasRazonSocial IdRazonNavigation { get; set; } = null!;
}
