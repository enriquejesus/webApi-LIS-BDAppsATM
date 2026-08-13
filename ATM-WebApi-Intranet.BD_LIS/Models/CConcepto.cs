using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CConcepto
{
    public int IdConceptoVale { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<CValeProvisional> CValeProvisionals { get; set; } = new List<CValeProvisional>();
}
