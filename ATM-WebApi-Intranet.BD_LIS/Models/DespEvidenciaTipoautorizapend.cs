using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEvidenciaTipoautorizapend
{
    public int IdTipopend { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespEvidencium> DespEvidencia { get; set; } = new List<DespEvidencium>();
}
