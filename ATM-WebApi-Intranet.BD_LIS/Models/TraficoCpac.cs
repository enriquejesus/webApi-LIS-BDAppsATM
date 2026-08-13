using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCpac
{
    public int IdCpac { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdConcepto { get; set; }

    public int LocalForaneo { get; set; }

    public string Status { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public virtual TraficoFactOtro IdConceptoNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCpacDet> TraficoCpacDets { get; set; } = new List<TraficoCpacDet>();
}
