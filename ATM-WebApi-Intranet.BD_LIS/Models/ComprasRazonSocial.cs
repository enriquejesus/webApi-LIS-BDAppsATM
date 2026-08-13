using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasRazonSocial
{
    public int IdRazon { get; set; }

    public string? Nombre { get; set; }

    public string? Direccion { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public int? Cp { get; set; }

    public string Rfc { get; set; } = null!;

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Fax { get; set; }

    public string? Calle { get; set; }

    public string? Colonia { get; set; }

    public int? Idcta1 { get; set; }

    public int? Idcta2 { get; set; }

    public int? Idcta3 { get; set; }

    public int? Idcta4 { get; set; }

    public int? Idcta5 { get; set; }

    public int? Idcta6 { get; set; }

    public int IdNivel1 { get; set; }

    public int IdNivel2 { get; set; }

    public string? Nombrecorto { get; set; }

    public string? Nombrelargo { get; set; }

    public int Pais { get; set; }

    public virtual ICollection<ContConfigcuentum> ContConfigcuenta { get; set; } = new List<ContConfigcuentum>();

    public virtual ICollection<ContTipoPoliza> ContTipoPolizas { get; set; } = new List<ContTipoPoliza>();

    public virtual ICollection<GeneralArea> GeneralAreas { get; set; } = new List<GeneralArea>();

    public virtual ICollection<GeneralNivel4> GeneralNivel4s { get; set; } = new List<GeneralNivel4>();

    public virtual ICollection<GeneralNivel5> GeneralNivel5s { get; set; } = new List<GeneralNivel5>();

    public virtual ICollection<GeneralNivel6> GeneralNivel6s { get; set; } = new List<GeneralNivel6>();

    public virtual ICollection<GeneralNivelesArea> GeneralNivelesAreas { get; set; } = new List<GeneralNivelesArea>();

    public virtual GeneralNivel1 IdNivel1Navigation { get; set; } = null!;

    public virtual GeneralNivel2 IdNivel2Navigation { get; set; } = null!;
}
