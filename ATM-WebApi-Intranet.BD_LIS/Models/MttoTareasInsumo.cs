using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTareasInsumo
{
    public int IdTareasInsumos { get; set; }

    public int IdTarea { get; set; }

    public string IdComprasInsumos { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal? Total { get; set; }

    public virtual ComprasInsumo IdComprasInsumosNavigation { get; set; } = null!;

    public virtual MttoTarea IdTareaNavigation { get; set; } = null!;
}
