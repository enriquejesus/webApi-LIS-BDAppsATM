using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralFamilia
{
    public int IdArticulo { get; set; }

    public int IdFamilia { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? CveFamilia { get; set; }

    public decimal? FacturacionRefacciones { get; set; }

    public virtual ICollection<GeneralSubfamilia> GeneralSubfamilia { get; set; } = new List<GeneralSubfamilia>();

    public virtual GeneralTipoArticulo IdArticuloNavigation { get; set; } = null!;

    public virtual ICollection<TraficoOtrofamilium> TraficoOtrofamilia { get; set; } = new List<TraficoOtrofamilium>();
}
