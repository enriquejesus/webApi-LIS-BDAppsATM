using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTareasCategoria
{
    public int IdTareaCategoria { get; set; }

    public int IdTarea { get; set; }

    public int? IdCategoria { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Duracion { get; set; }

    public decimal? Total { get; set; }

    public string? FacturacionCpto { get; set; }

    public decimal? FacturacionValor { get; set; }

    public virtual PersonalCatalogoCategorium? IdCategoriaNavigation { get; set; }

    public virtual MttoTarea IdTareaNavigation { get; set; } = null!;
}
