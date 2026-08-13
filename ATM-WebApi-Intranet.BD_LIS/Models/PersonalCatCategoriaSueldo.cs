using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalCatCategoriaSueldo
{
    public int IdCatecons { get; set; }

    public int IdCategoria { get; set; }

    public decimal SueldoFijoMov { get; set; }

    public decimal SueldoConvenio { get; set; }

    public int IdConceptoFijo { get; set; }

    public decimal? MontoIspt { get; set; }

    public decimal? MontoImss { get; set; }

    public int? IdConceptoIspt { get; set; }

    public int? IdConceptoImss { get; set; }

    public string? Estatus { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;

    public virtual TraficoConcepto IdConceptoFijoNavigation { get; set; } = null!;
}
