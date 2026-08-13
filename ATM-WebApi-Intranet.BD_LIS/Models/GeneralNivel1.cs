using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralNivel1
{
    public int IdNivel1 { get; set; }

    public string Nombrecorto { get; set; } = null!;

    public string Nombrelargo { get; set; } = null!;

    public virtual ICollection<ComprasRazonSocial> ComprasRazonSocials { get; set; } = new List<ComprasRazonSocial>();

    public virtual ICollection<GeneralArea> GeneralAreas { get; set; } = new List<GeneralArea>();

    public virtual ICollection<GeneralNivel2> GeneralNivel2s { get; set; } = new List<GeneralNivel2>();

    public virtual ICollection<GeneralNivel4> GeneralNivel4s { get; set; } = new List<GeneralNivel4>();

    public virtual ICollection<GeneralNivel5> GeneralNivel5s { get; set; } = new List<GeneralNivel5>();

    public virtual ICollection<GeneralNivel6> GeneralNivel6s { get; set; } = new List<GeneralNivel6>();

    public virtual ICollection<GeneralNivelesArea> GeneralNivelesAreas { get; set; } = new List<GeneralNivelesArea>();
}
