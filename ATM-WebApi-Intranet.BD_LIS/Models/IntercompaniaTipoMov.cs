using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class IntercompaniaTipoMov
{
    public int TipoMov { get; set; }

    public string? DescMov { get; set; }

    public virtual ICollection<IntercompaniaMovimiento> IntercompaniaMovimientos { get; set; } = new List<IntercompaniaMovimiento>();
}
