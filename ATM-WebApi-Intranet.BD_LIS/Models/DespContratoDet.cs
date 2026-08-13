using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContratoDet
{
    public int IdContratodet { get; set; }

    public int IdContrato { get; set; }

    public virtual ICollection<DespContratoDetConcepto> DespContratoDetConceptos { get; set; } = new List<DespContratoDetConcepto>();

    public virtual ICollection<DespContratoDetOrigDe> DespContratoDetOrigDes { get; set; } = new List<DespContratoDetOrigDe>();

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;
}
