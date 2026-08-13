using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaFiltro
{
    public int IdAlarmaFiltro { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdAlarma { get; set; }

    public string Condicion { get; set; } = null!;

    public long IncluirTabla { get; set; }

    public string? Tabla { get; set; }

    public int TipoDato { get; set; }

    public virtual ICollection<AlarmaDetalle> AlarmaDetalles { get; set; } = new List<AlarmaDetalle>();

    public virtual Alarma IdAlarmaNavigation { get; set; } = null!;
}
